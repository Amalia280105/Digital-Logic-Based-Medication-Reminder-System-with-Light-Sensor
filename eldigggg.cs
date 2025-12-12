using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static int state = 0;
    static int actuators = 0;

    static void UpdateFSM(int sensor)
    {
        switch (state)
        {
            case 0:
                if (sensor == 1) state = 1;
                break;
            case 1:
                if (sensor == 2) state = 2;
                break;
            case 2:
                if (sensor == 4) state = 3;
                break;
            case 3:
                state = 0;
                break;
        }

        switch (state)
        {
            case 1: actuators = 1; break;
            case 2: actuators = 2; break;
            case 3: actuators = 4; break;
            default: actuators = 0; break;
        }
    }

    static void Main()
    {
        List<int> sensorValues = new List<int>()
        {
            0,0,0, // reset
            1,0,2,0,4,0
        };

        Console.WriteLine("Simulasi FSM Obat - Console C# (.NET 10)\n");
        Console.WriteLine("Time\tSensor\tState\tActuator");
        Console.WriteLine("-------------------------------------");

        int time = 0;
        foreach (var sensor in sensorValues)
        {
            UpdateFSM(sensor);
            Console.WriteLine($"{time}\t{Convert.ToString(sensor, 2).PadLeft(6, '0')}\t{Convert.ToString(state, 2).PadLeft(3, '0')}\t{Convert.ToString(actuators, 2).PadLeft(6, '0')}");
            time += 10;
            Thread.Sleep(300);
        }

        Console.WriteLine("\nSelesai. Tekan Enter untuk keluar...");
        Console.ReadLine();
    }
}