using System;
using System.Linq;
using HidSharp;
using vJoyInterfaceWrap;

class Program
{
    private const ushort MOZA_VID = 0x346E;
    private const ushort MOZA_PID = 0x0003;

    private const uint VJOY_ID = 1;

    // Assumed raw range for each 16-bit pedal value.
    private const int RAW_MIN = 0;
    private const int RAW_MAX = 65535;

    static void Main()
    {
        var device = DeviceList.Local
            .GetHidDevices(MOZA_VID, MOZA_PID)
            .FirstOrDefault();

        if (device == null)
        {
            Console.WriteLine("MOZA pedal not found (VID 346E, PID 0003).");
            return;
        }

        Console.WriteLine($"Found: {device.GetFriendlyName() ?? "MOZA pedal"}");

        var vjoy = new vJoy();

        if (!vjoy.vJoyEnabled() || !vjoy.AcquireVJD(VJOY_ID))
        {
            Console.WriteLine("Could not acquire vJoy device 1.");
            return;
        }

        var axisA = HID_USAGES.HID_USAGE_RX;
        var axisB = HID_USAGES.HID_USAGE_RY;
        var axisC = HID_USAGES.HID_USAGE_SL0;

        long maxA = 0, maxB = 0, maxC = 0;

        if (!vjoy.GetVJDAxisMax(VJOY_ID, axisA, ref maxA) ||
            !vjoy.GetVJDAxisMax(VJOY_ID, axisB, ref maxB) ||
            !vjoy.GetVJDAxisMax(VJOY_ID, axisC, ref maxC))
        {
            Console.WriteLine("Enable RX, RY, and Slider 0 on vJoy device 1 in vJoyConf.");
            return;
        }

        Console.WriteLine("Mapping A→RX, B→RY, C→Slider 0. Press Ctrl+C to exit.");

        try
        {
            using var stream = device.Open();
            var buffer = new byte[device.GetMaxInputReportLength()];

            while (true)
            {
                try
                {
                    int count = stream.Read(buffer, 0, buffer.Length);

                    // Report layout: byte 0 is report ID; then three 16-bit values.
                    if (count < 7)
                        continue;

                    int rawA = BitConverter.ToUInt16(buffer, 1);
                    int rawB = BitConverter.ToUInt16(buffer, 3);
                    int rawC = BitConverter.ToUInt16(buffer, 5);

                    int outputA = Map(rawA, RAW_MIN, RAW_MAX, (int)maxA);
                    int outputB = Map(rawB, RAW_MIN, RAW_MAX, (int)maxB);
                    int outputC = Map(rawC, RAW_MIN, RAW_MAX, (int)maxC);

                    vjoy.SetAxis(outputA, VJOY_ID, axisA);
                    vjoy.SetAxis(outputB, VJOY_ID, axisB);
                    vjoy.SetAxis(outputC, VJOY_ID, axisC);

                    Console.Write(
                        $"\rA={rawA,5} B={rawB,5} C={rawC,5}   ");
                }
                catch (TimeoutException)
                {
                    // Wait for the next report.
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nHID read error: {ex.Message}");
        }
        finally
        {
            vjoy.RelinquishVJD(VJOY_ID);
        }
    }

    private static int Map(int value, int rawMin, int rawMax, int outputMax)
    {
        if (rawMax <= rawMin)
            return 0;

        value = Math.Clamp(value, rawMin, rawMax);

        return (int)((value - rawMin) *
            (double)outputMax / (rawMax - rawMin));
    }
}
