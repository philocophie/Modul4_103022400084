using System;
using System.Collections.Generic;
using System.Text;

namespace Modul4_103022400084
{
    internal class MesinKopi
    {
        enum State
        {
            OFF,
            STANDBY,
            BREWING,
            MAINTENANCE
        }

        private State state = State.OFF;
        public void ChangeState(string action)
        {
            switch (state)
            {
                case State.OFF:
                    if (action == "POWER_ON")
                    {
                        state = State.STANDBY;
                        Console.WriteLine("Mesin Off berubah menjadi Standby");
                    }
                    else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;
                case State.STANDBY:
                    if (action == "START_BREW")
                    {
                        state = State.BREWING;
                        Console.WriteLine("Mesin Standby berubah menjadi Brewing");
                    }
                    else if (action == "POWER_OFF")
                    {
                        state = State.OFF;
                        Console.WriteLine("Mesin Standby berubah menjadi Off");
                    }
                    else if (action == "START_MAINTENANCE")
                    {
                        Console.WriteLine("Mesin Standby berubah menjadi Maintenance");
                        state = State.MAINTENANCE;
                    }
                    else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;
                case State.BREWING:
                    if (action == "FINISH_BREW")
                    {
                        state = State.STANDBY;
                        Console.WriteLine("Mesin Brewing berubah menjadi Standby");
                    }
                    else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;
                case State.MAINTENANCE:
                    if (action == "FINISH_MAINTENANCE")
                    {
                        state = State.STANDBY;
                        Console.WriteLine("Mesin Maintenance berubah menjadi Standby");
                    }
                    else
                    {
                        Console.WriteLine("Perubahan state tidak valid");
                    }
                    break;
            }
        }
    }
}

