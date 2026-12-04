# How the UI uses the Business Layer (BL)

The UI never touches the database and never builds `clsPatient`, `clsDoctor` or `clsAppointment` by itself.
It only calls the three services below. Everything the UI needs comes back from them.

## 1. Setup (once, when the program starts)

Create each service **once** and pass the same objects to every form.
If a form creates its own service, it gets a different, empty tree.

```csharp
var patientService = new clsPatientService();
var doctorService  = new DoctorsService();

patientService.loadOnStartup();    // loads all patients from the database into memory
doctorService.LoadDoctors();       // loads all doctors from the database into memory

var bookingService = new BookingService(patientService, doctorService);
```

The UI project must reference the BL project.

## 2. How results look

- Most methods return `clsValidationResult`: check `result.IsValid`. If it is false, show `result.Errors` (a `List<string>`).
- Booking methods return `BookingResult`: check `IsSuccess`. Errors are in `ValidationResult.Errors`. The new appointment is in `Appointment`.
- Lists come from our own `LinkedList<T>`. Loop with `for (int i = 0; i < list.Length; i++)` and read `list[i]`.

## 3. Patients (`clsPatientService`)

| Job | Call |
|---|---|
| Register | `Register(name, email, phoneNumber, socialID, out int patientID)` returns `clsValidationResult` |
| Search by name | `SearchByName(name)` returns a list of `clsPatient` |
| All patients | `GetAll()` |
| One patient | `GetByIDFromBST(id)` |
| Edit | `Update(id, name, email, phoneNumber, socialID)` |
| Delete | `DeleteFromTree(id)` |

## 4. Doctors (`DoctorsService`)

| Job | Call |
|---|---|
| Specialty list for a combo box | `DoctorsService.GetSpecialties()` (static) |
| Doctors of a specialty | `GetBySpecialty(enDoctorSpecialty)` |
| Search by name | `SearchByName(name)` |
| All doctors | `GetAllDoctors()` |
| One doctor | `GetDoctorByID(id)` |
| Register | `RegisterDoctor(name, email, phone, socialID, specialty, startTime, endTime, sessionTime)` (sessionTime in minutes) |
| Edit | `UpdateDoctor(id, name, email, phone, socialID, specialty)` (the schedule is set at registration only) |
| Delete | `DeleteDoctor(id)` |
| Free times of a day | `GetAvailableSlotsForDoctor(doctorID, date)` returns a list of `clsSlots` (`Date`, `StartTime`, `EndTime`) |

To draw booked times crossed out: call `doctor.GenerateSlots(date)` for all times of the day,
and `GetAvailableSlotsForDoctor(...)` for the free ones. A time that is in the first list but not in the second is booked.

## 5. Appointments (`BookingService`)

| Job | Call |
|---|---|
| Book (existing patient) | `BookAppointment(patientID, doctorID, date, startTime, endTime)` |
| Book (first-time patient) | `BookWithNewPatient(name, email, phone, socialID, doctorID, date, startTime, endTime)` |
| Cancel | `CancelAppointment(appointmentID)` |
| Reschedule (same or other doctor) | `RescheduleAppointment(appointmentID, newDoctorID, newDate, newStart, newEnd)` |
| Mark as done | `CompleteAppointment(appointmentID)` |
| Mark as not shown | `MarkNoShow(appointmentID)` |

Notes:

- Appointments are saved as `Confirmed`.
- Show the Cancel and Reschedule buttons only when the status is `Pending` or `Confirmed`.
- `BookWithNewPatient`: if the patient was registered but the booking failed, `NewPatientID` holds the new id.
  Keep it and use `BookAppointment` next time. Do not register the same patient again.
- A patient's appointments: `patient.GetAppointmentHistory()`.

## 6. Not ready yet

- Waiting list.
- Loading a patient's old appointments from the database. For now the history only has appointments booked while the program was running.
- Searching patients by phone number or national ID.
