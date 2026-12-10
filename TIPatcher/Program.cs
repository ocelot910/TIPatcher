using TIPatcher.Loggers;

namespace TIPatcher;

public static class Program
{
    public static int Main()
    {
        ConsoleLogger logger = new("[TIPatcher]", ConsoleColor.Cyan);

        ConsoleHost consoleHost = new(logger);

        consoleHost.Execute();

        Wait(logger);
        return 0;
    }

    private static void Wait(ILogger logger)
    {
        logger.Log("Press any key to exit...");
        logger.WaitForInput();
    }

    //private static string _invalidInput => "invalid input!";
    //private static string _help =>
    //        """
    //        TIPatcher

    //        Note: 
    //        You need the TI-Nspire CX CAS Student Software installed.

    //        Commands:
    //        -o, --output <OUTPUTDIR>    | Outputs patched jar to OUTPUTDIR. 
    //                                      If not specified, OUTPUTDIR is the running directory.
    //        -j, --jar <PATHTODOCFW.JAR> | Uses docfw.jar at path. If this argument isn't specified, 
    //                                      the patcher uses the docfw.jar from the TI-Nspire CX Cas Student
    //                                      Software installation
    //        """;

}