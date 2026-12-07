using System.Text.Json;
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Repositories.Interface;
using Microsoft.Maui.Storage;

namespace EmployeeManagementMAUI.Services;

public sealed class InspectionBackupService
{
    public const string BackupFileName = "inspections.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly IInspectionRepository _repository;

    public InspectionBackupService(IInspectionRepository repository)
    {
        _repository = repository;
    }

    public string BackupFilePath =>Path.Combine(FileSystem.AppDataDirectory, BackupFileName);

    public async Task ExportAsync()
    {
        var inspections = await _repository.GetAllAsync();
        var json = JsonSerializer.Serialize(inspections, JsonOptions);

        await File.WriteAllTextAsync(BackupFilePath, json);
    }

    public async Task<int> ImportAsync()
    {
        var json = await File.ReadAllTextAsync(BackupFilePath);
        var inspections = JsonSerializer.Deserialize<List<Inspection>>(json, JsonOptions);

        if (inspections is null || inspections.Any(inspection => inspection is null))
            throw new InvalidDataException("The backup must contain a JSON array of inspections.");

        if (inspections.Any(inspection => inspection.Id <= 0) ||
            inspections.Select(inspection => inspection.Id).Distinct().Count() != inspections.Count)
        {
            throw new InvalidDataException("Inspection IDs in the backup must be unique and positive.");
        }

        await _repository.ReplaceAllAsync(inspections);
        return inspections.Count;
    }
}
