
using OHM.Domain.Enums;

namespace OHM.Domain.Entities;

public class Pump : IndustrialEquipment
{
    public double RatedFlowRate { get; private set; } // m³/h
    public double RatedHead { get; private set; }     // metres
    public double RatedPower { get; private set; }    // kW
    public double OperatingSpeed { get; private set; } // RPM

    protected Pump()
    {
    }

    public Pump(
        string equipmentCode,
        string name,
        string manufacturer,
        string model,
        DateTime installationDate,
        double ratedFlowRate,
        double ratedHead,
        double ratedPower,
        double operatingSpeed)
        : base(equipmentCode, name, manufacturer, model, installationDate)
    {
        if (ratedFlowRate <= 0)
            throw new ArgumentException("Rated flow rate must be positive.");

        if (ratedHead <= 0)
            throw new ArgumentException("Rated head must be positive.");

        if (ratedPower <= 0)
            throw new ArgumentException("Rated power must be positive.");

        if (operatingSpeed <= 0)
            throw new ArgumentException("Operating speed must be positive.");

        RatedFlowRate = ratedFlowRate;
        RatedHead = ratedHead;
        RatedPower = ratedPower;
        OperatingSpeed = operatingSpeed;
    }
}
