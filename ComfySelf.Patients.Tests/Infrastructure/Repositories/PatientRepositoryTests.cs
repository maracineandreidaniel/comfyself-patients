
using ComfySelf.Patients.Domain.Models;
using ComfySelf.Patients.Infrastructure.Data;
using ComfySelf.Patients.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ComfySelf.Patients.Tests.Infrastructure.Repositories;

[TestFixture]
public sealed class PatientRepositoryTests
{
    private SqliteConnection _connection = null!;
    private PatientsDbContext _dbContext = null!;
    private PatientRepository _repository = null!;

    [SetUp]
    public async Task SetUp()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();

        DbContextOptions<PatientsDbContext> options = new DbContextOptionsBuilder<PatientsDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new PatientsDbContext(options);

        await _dbContext.Database.EnsureCreatedAsync();

        _repository = new PatientRepository(_dbContext);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _dbContext.DisposeAsync();
        await _connection.DisposeAsync();
    }

    private static Patient CreatePatient() => new Patient
    {
        Id = Guid.NewGuid(),
        Name = "Patient1"
        // Add any other required Patient properties here.
    };

    [Test]
    public async Task CreatePatient_ShouldSavePatientToDatabase()
    {
        // Arrange
        Patient patient = CreatePatient();

        // Act
        await _repository.CreatePatient(patient, CancellationToken.None);

        // Assert
        Patient? savedPatient = await _dbContext.Patients
            .FirstOrDefaultAsync(p => p.Id == patient.Id);

        Assert.That(savedPatient, Is.Not.Null);
        Assert.That(savedPatient!.Id, Is.EqualTo(patient.Id));
    }

    [Test]
    public async Task ExistsPatient_WhenPatientExists_ShouldReturnTrue()
    {
        // Arrange
        Patient patient = CreatePatient();

        await _dbContext.Patients.AddAsync(patient);
        await _dbContext.SaveChangesAsync();

        // Act
        bool result = await _repository.ExistsPatient(
            patient.Id,
            CancellationToken.None);

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public async Task ExistsPatient_WhenPatientDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        var patientId = Guid.NewGuid();

        // Act
        bool result = await _repository.ExistsPatient(
            patientId,
            CancellationToken.None);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task GetPatientById_WhenPatientExists_ShouldReturnPatient()
    {
        // Arrange
        Patient patient = CreatePatient();

        await _dbContext.Patients.AddAsync(patient);
        await _dbContext.SaveChangesAsync();

        // Act
        Patient? result = await _repository.GetPatientById(
            patient.Id,
            CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(patient.Id));
    }

    [Test]
    public async Task GetPatientById_WhenPatientDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var patientId = Guid.NewGuid();

        // Act
        Patient? result = await _repository.GetPatientById(
            patientId,
            CancellationToken.None);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetAllPatients_WhenPatientsExist_ShouldReturnAllPatients()
    {
        // Arrange
        var patients = new List<Patient>
        {
            CreatePatient(),
            CreatePatient(),
            CreatePatient()
        };

        await _dbContext.Patients.AddRangeAsync(patients);
        await _dbContext.SaveChangesAsync();

        // Act
        List<Patient> result = await _repository.GetAllPatients(
            CancellationToken.None);

        // Assert
        Assert.That(result, Has.Count.EqualTo(3));
    }

    [Test]
    public async Task DeletePatient_WhenPatientExists_ShouldRemovePatient()
    {
        // Arrange
        Patient patient = CreatePatient();

        await _dbContext.Patients.AddAsync(patient);
        await _dbContext.SaveChangesAsync();

        // Act
        await _repository.DeletePatient(
            patient.Id,
            CancellationToken.None);

        // Assert
        bool exists = await _dbContext.Patients
            .AnyAsync(p => p.Id == patient.Id);

        Assert.That(exists, Is.False);
    }

    [Test]
    public void DeletePatient_WhenPatientDoesNotExist_ShouldNotThrow()
    {
        // Arrange
        var patientId = Guid.NewGuid();

        // Act & Assert
        Assert.DoesNotThrowAsync(async () =>
            await _repository.DeletePatient(
                patientId,
                CancellationToken.None));
    }
}
