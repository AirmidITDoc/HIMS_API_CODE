# Patient Mobile App Authentication

Patient mobile authentication is stored in and validated against `dbo.Patient_Users`.
Hospital/staff Login V2 behavior is separate and unchanged.

## Database setup

Apply:

`Web Apps/HIMS.API/DbData/Patient_Users.sql`

The script is idempotent. It creates `Patient_Users`, enforces a unique
`MobileNo`, and imports eligible existing home-collection and lab patients that
have a mobile number and date of birth.

Registration also creates or reuses the linked clinical
`T_HomeCollectionPatientRegistartion` record, so the existing profile selection,
unit selection, services, history, and home-collection flows continue to work.

Important columns:

| Column | Purpose |
|---|---|
| `PatientUserId` | Patient authentication identity |
| `PatientRegId`, `LabPatientId` | Links to existing patient/clinical records |
| `UnitId` | Default patient unit |
| Patient fields | Name, gender, date of birth, age, address and mobile |
| `MobileNo` | Unique login/registration mobile number |
| `OtpDetailsJson` | OTP JSON, reference, expiry, channel and verification status |
| `AuthorisedToken` | Current patient JWT |
| `TokenExpiresAtUtc` | Server-side token expiry |
| `IsActive` | Controls patient-session access |

OTP JSON example:

```json
{
  "Code": "123456",
  "ReferenceId": "req-...",
  "ExpiresAtUtc": "2026-11-29T12:30:00Z",
  "Channel": "Default",
  "Verified": false,
  "VerifiedAtUtc": null
}
```

## Configuration

```json
"LoginV2": {
  "MobileSessionDays": 180
},
"PatientOtp": {
  "LoginMethod": "OtpOrDateOfBirth",
  "EnableSms": false,
  "EnableWhatsApp": false,
  "DefaultOtp": "123456",
  "OtpExpiryMinutes": 5
}
```

- `PatientOtp:LoginMethod` accepts:
  - `Otp`: OTP only.
  - `DateOfBirth`: date of birth only, in `ddMMyy` format.
  - `OtpOrDateOfBirth`: either OTP or date of birth.
- `EnableSms` and `EnableWhatsApp` select delivery channels.
- `DefaultOtp` is used when SMS and WhatsApp are both disabled.
- `OtpExpiryMinutes` controls OTP validity. Default: 5.
- `MobileSessionDays` is clamped to 90-180 days and is currently 180.

## 1. Register patient

**Endpoint:** `POST /api/v1/Patient/patientDummyDataInsert`

Unauthenticated request:

```json
{
  "patientRegId": 0,
  "unitId": 1,
  "prefixId": 1,
  "firstName": "Amol",
  "middleName": "",
  "lastName": "Sharma",
  "genderId": 1,
  "dateofBirth": "1999-11-01T00:00:00",
  "ageY": 26,
  "ageM": 0,
  "ageD": 0,
  "mobileNo": "8999999999",
  "address": "Pune",
  "patRegId": 0
}
```

Success: HTTP 200. The response data contains `patientUserId`,
`patientRegId`, and `mobileNo`.

Duplicate `MobileNo`: HTTP 409. Registration does not create a login token;
the patient signs in after registration.

## 2. Start sign-in / send OTP

**Endpoint:** `POST /api/v1/auth/send-otp`

```json
{
  "mobileNo": "8999999999"
}
```

The mobile is validated against `Patient_Users`. If it is absent or inactive,
the API returns HTTP 404.

OTP-enabled response:

```json
{
  "status": "success",
  "message": "OTP sent successfully",
  "reference_id": "req-...",
  "login_method": "OtpOrDateOfBirth",
  "requires_otp": true
}
```

For `DateOfBirth`, `requires_otp` is `false` and the message instructs the
user to enter `ddMMyy`.

The legacy `mobile_number`/`hospital_id` input remains accepted.

## 3. Verify OTP or date of birth

**Endpoint:** `POST /api/v1/auth/verify-otp`

```json
{
  "mobileNo": "8999999999",
  "otp": "123456",
  "reference_id": "req-..."
}
```

For date-of-birth login, send the six-digit `ddMMyy` value in `otp`.
`reference_id` may be omitted for the documented contract, or supplied for
OTP-reference validation.

Success:

```json
{
  "status": "success",
  "message": "Login successful",
  "token": "<patient-jwt>",
  "patient": {
    "patientUserId": 123,
    "patientRegId": 456,
    "unitId": 1,
    "customerId": 123,
    "customerName": "Amol Sharma",
    "mobileNumber": "8999999999",
    "regId": 456,
    "dateOfBirth": "1999-11-01"
  }
}
```

The JWT is also written to `Patient_Users.AuthorisedToken`; its UTC expiry is
written to `TokenExpiresAtUtc`.

OTP validation is strict:

- The submitted code must match the OTP JSON currently stored for the patient.
- `ExpiresAtUtc` must be later than the current UTC time.
- A consumed OTP cannot be reused.
- An expired OTP is cleared from `OtpDetailsJson` and returns HTTP 400.

For `OtpOrDateOfBirth`, the DOB credential is evaluated independently. If the
submitted value exactly matches an existing OTP, that value is first subject to
the OTP expiry/reference rules and is never accepted as an expired OTP.

The legacy `mobile_number` input remains accepted.

## Session validation

Patient JWTs include `patientId`, `mobile`, `authType=PatientOtp`, and `name`.
For protected mobile endpoints, the API validates all of the following:

1. JWT signature, issuer, audience and JWT lifetime.
2. Matching active `Patient_Users` record.
3. Matching stored `AuthorisedToken`.
4. `TokenExpiresAtUtc` has not elapsed.

The Flutter app stores the token and an identical 180-day local expiry. A
session-expired dialog is shown only when the stored local expiry has actually
elapsed; ordinary API/business errors do not clear a valid token.

Requests continue to send `Authorization: Bearer <token>` and the selected
unit scope. Existing post-login profile/unit selection and patient record
switching continue to use the linked clinical records.

## Patient-mobile endpoints

Mobile-only endpoints use the `/api/v1/mobile/patient` prefix:

- `GET /signup-options`: anonymous; active prefix and gender data required by
  first-time registration.
- `GET /prefixes`: anonymous; active patient title prefixes.
- `GET /genders`: anonymous; active genders.
- `POST /register`: anonymous first-time registration; alias of
  `/api/v1/Patient/patientDummyDataInsert`.
- `GET /profiles`: requires and validates the current patient JWT.

The anonymous metadata endpoints expose only registration lookup fields. Every
authenticated patient-mobile endpoint continues through the same patient-token
and `Patient_Users` session validation.

## Post-login profile selection

After OTP/DOB authentication, the app requests:

`GET /api/v1/mobile/patient/profiles`

with the patient bearer token and selected unit headers. The legacy
`/api/v1/auth/profiles` alias remains available. The endpoint validates
the mobile number from the patient JWT and returns every matching record from:

- `T_HomeCollectionPatientRegistartion`
- `T_LabPatientRegistration`

Profiles retain their source and record identifier so the existing detail
endpoints can load the selected record. Lab profiles are ordered by their
latest modified/created/registration date; home-collection profiles are ordered
by descending `PatientRegId` when activity dates are unavailable.

The API marks the first profile as `isDefault`, and the mobile UI preselects it.
The selection remains changeable until the user presses **Continue**. The
selected source record is then loaded into the same profile/service flow used
previously.

This profile screen is the first screen after successful authentication. The
hospital selected on the login screen remains available as the initial unit;
the selected profile can update that unit before the dashboard loads.

## Error behavior

- `400`: invalid credential, expired OTP, or invalid registration payload.
- `404`: no active `Patient_Users` record; user must sign up.
- `409`: mobile number already registered.
- `401`: token is invalid, mismatched, inactive, or actually expired.
