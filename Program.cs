using Modul4_103022400084;

class Program {
    static void Main(string[] args)
    {
       MesinKopi mesinKopi = new MesinKopi();
        mesinKopi.ChangeState("POWER_ON");
        mesinKopi.ChangeState("START_BREW");
        mesinKopi.ChangeState("FINISH_BREW");
        mesinKopi.ChangeState("START_MAINTENANCE");
        mesinKopi.ChangeState("FINISH_MAINTENANCE");
        mesinKopi.ChangeState("POWER_OFF");
        mesinKopi.ChangeState("INVALID_ACTION");
    }
}
