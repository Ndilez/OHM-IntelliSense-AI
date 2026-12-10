
namespace OHM.Domain.Entities;

public class IndustrialEquipment
{
    public Guid Id { get; private set; }

    public string EquipmentCode { get; private set; }

    public string Name { get; private set; }

    public string Manufacturer { get; private set; }

    public string Model { get; private set; }

    public DateTime InstallationDate { get; private set; }

    public bool IsOperational { get; private set; }

    protected IndustrialEquipment()
    {
        EquipmentCode = string.Empty;
        Name = string.Empty;
        Manufacturer = string.Empty;
        Model = string.Empty;
    }

    public IndustrialEquipment(
        string equipmentCode,
        string name,
        string manufacturer,
        string model,
        DateTime installationDate)
    {
        if (string.IsNullOrWhiteSpace(equipmentCode))
            throw new ArgumentException("Equipment code is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Equipment name is required.");

        Id = Guid.NewGuid();
        EquipmentCode = equipmentCode;
        Name = name;
        Manufacturer = manufacturer;
        Model = model;
        InstallationDate = installationDate;
        IsOperational = true;
    }

    public void MarkOperational()
    {
        IsOperational = true;
    }

    public void MarkOutOfService()
    {
        IsOperational = false;
    }
}
