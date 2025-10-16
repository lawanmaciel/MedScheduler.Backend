using Asp.Versioning;
using Asp.Versioning.Builder;
using MedScheduler.Application.Contracts;
using MedScheduler.Application.Dtos.Requests;
using MedScheduler.Application.Dtos.Requests.Doctor;
using MedScheduler.Application.Dtos.Requests.Patient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedScheduler.Api.Endpoints;

public static partial class DefaultEndpoints
{
    public static void MapDefaultEndpoints(this IVersionedEndpointRouteBuilder app)
    {
        const string routePrefix = "/api/v";
        
        app.MapEndpointsV1(routePrefix, "1");
    }

    private static IVersionedEndpointRouteBuilder MapEndpointsV1(
        this IVersionedEndpointRouteBuilder versionedEndpoint,
        string routePrefix, string version)
    {
        var endpointsV1 = versionedEndpoint
            .MapGroup($"{routePrefix}{version}/")
            .HasApiVersion(new ApiVersion(1, 0));

        var userGroup = endpointsV1.MapGroup("users")
            .WithTags("Usuários");

        userGroup.MapPost("auth/login",
                (IUserService userService, [FromBody] UserLoginRequest req) => userService.UserLogin(req))
            .WithName("UserLogin")
            .WithOpenApi();

        userGroup.MapPost("create",
                async ([FromServices] IUserService userService, [FromBody] UserCreateRequest req) =>
                {
                    await userService.CreateUser(req);
                    return Results.Created($"/api/v1/users/{req.Email}", null);
                })
            .WithName("UserCreate")
            .WithOpenApi();

        userGroup.MapGet("profile",
                async ([FromServices] IUserService userService) =>
                {
                    var profile = await userService.GetUserProfile();
                    return Results.Ok(profile);
                })
            .WithName("UserGetProfile")
            .RequireAuthorization()
            .WithOpenApi();

        var doctorGroup = endpointsV1.MapGroup("doctor")
            .WithTags("Médicos");

        doctorGroup.MapPost("schedule/create",
                async ([FromServices] IDoctorService doctorService, [FromBody] DoctorScheduleCreateRequest req) =>
                {
                    await doctorService.CreateDoctorSchedule(req);
                    return Results.Created("/api/v1/doctor/schedule", null);
                })
            .WithName("DoctorCreateSchedule")
            .RequireAuthorization("Doctor")
            .WithOpenApi();

        doctorGroup.MapGet("schedule/all",
                async ([FromServices] IDoctorService doctorService) =>
                {
                    var schedules = await doctorService.GetAllDoctorSchedules();
                    return Results.Ok(schedules);
                })
            .WithName("DoctorGetAllSchedules")
            .RequireAuthorization("Doctor")
            .WithOpenApi();

        doctorGroup.MapGet("schedule/{id:long}",
                async ([FromServices] IDoctorService doctorService, long id) =>
                {
                    var schedule = await doctorService.GetDoctorScheduleById(id);
                    return schedule is not null ? Results.Ok(schedule) : Results.NotFound();
                })
            .WithName("DoctorGetScheduleById")
            .RequireAuthorization("Doctor")
            .WithOpenApi();

        doctorGroup.MapPut("schedule/update",
                async ([FromServices] IDoctorService doctorService, [FromBody] DoctorScheduleUpdateRequest req) =>
                {
                    await doctorService.UpdateDoctorSchedule(req);
                    return Results.NoContent();
                })
            .WithName("DoctorUpdateSchedule")
            .RequireAuthorization("Doctor")
            .WithOpenApi();

        doctorGroup.MapDelete("schedule/{id:long}",
                async ([FromServices] IDoctorService doctorService, long id) =>
                {
                    await doctorService.DeleteDoctorSchedule(id);
                    return Results.NoContent();
                })
            .WithName("DoctorDeleteSchedule")
            .RequireAuthorization("Doctor")
            .WithOpenApi();

        var patientGroup = endpointsV1.MapGroup("patient")
            .WithTags("Pacientes");

        patientGroup.MapGet("schedules/available",
                async ([FromServices] IDoctorService doctorService) =>
                {
                    var availableSchedules = await doctorService.GetAvailableSchedules();
                    return Results.Ok(availableSchedules);
                })
            .WithName("PatientGetAvailableSchedules")
            .RequireAuthorization("Patient")
            .WithOpenApi();

        patientGroup.MapPost("schedules/book",
                async ([FromServices] IDoctorService doctorService, [FromBody] PatientScheduleBookRequest req) =>
                {
                    await doctorService.BookSchedule(req);
                    return Results.Created("/api/v1/patient/schedules", null);
                })
            .WithName("PatientBookSchedule")
            .RequireAuthorization("Patient")
            .WithOpenApi();

        patientGroup.MapGet("schedules/my",
                async ([FromServices] IPatientScheduleService patientScheduleService) =>
                {
                    var schedules = await patientScheduleService.GetPatientSchedules();
                    return Results.Ok(schedules);
                })
            .WithName("PatientGetMySchedules")
            .RequireAuthorization("Patient")
            .WithOpenApi();

        patientGroup.MapGet("schedules/{id:long}",
                async ([FromServices] IPatientScheduleService patientScheduleService, long id) =>
                {
                    var schedule = await patientScheduleService.GetPatientScheduleById(id);
                    return schedule is not null ? Results.Ok(schedule) : Results.NotFound();
                })
            .WithName("PatientGetScheduleById")
            .RequireAuthorization("Patient")
            .WithOpenApi();

        patientGroup.MapPost("schedules/create",
                async ([FromServices] IPatientScheduleService patientScheduleService, [FromBody] PatientScheduleCreateRequest req) =>
                {
                    await patientScheduleService.CreatePatientSchedule(req);
                    return Results.Created("/api/v1/patient/schedules", null);
                })
            .WithName("PatientCreateSchedule")
            .RequireAuthorization("Patient")
            .WithOpenApi();

        patientGroup.MapDelete("schedules/{id:long}",
                async ([FromServices] IPatientScheduleService patientScheduleService, long id) =>
                {
                    await patientScheduleService.CancelPatientSchedule(id);
                    return Results.NoContent();
                })
            .WithName("PatientCancelSchedule")
            .RequireAuthorization("Patient")
            .WithOpenApi();

        return versionedEndpoint;
    }
}
