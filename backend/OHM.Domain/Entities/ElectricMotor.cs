
namespace OHM.Domain.Entities;

public class ElectricMotor : IndustrialEquipment
{
    public double RatedPower { get; private set; }       // kW
    public double RatedVoltage { get; private set; }     // V
    public double RatedCurrent { get; private set; }     // A
    public double RatedSpeed { get; private set; }       // RPM
    public double PowerFactor { get; private set; }

    protected ElectricMotor()
    {
    }

    public ElectricMotor(
        string equipmentCode,
        string name,
        string manufacturer,
        string model,
        DateTime installationDate,
        double ratedPower,
        double ratedVoltage,
        double ratedCurrent,
        double ratedSpeed,
        double powerFactor)
        : base(equipmentCode, name, manufacturer, model, installationDate)
    {
        if (ratedPower <= 0 || ratedVoltage <= 0 ||
            ratedCurrent <= 0 || ratedSpeed <= 0)
            throw new ArgumentException("Motor ratings must be positive.");

        if (powerFactor <= 0 || powerFactor > 1)
            throw new ArgumentOutOfRangeException(
                nameof(powerFactor), "Power factor must be greater than 0 and at most 1.");

        RatedPower = ratedPower;
        RatedVoltage = ratedVoltage;
        RatedCurrent = ratedCurrent;
        RatedSpeed = ratedSpeed;
        PowerFactor = powerFactor;
    }
}
