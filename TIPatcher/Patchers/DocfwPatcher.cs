using JavaResolver;
using JavaResolver.Class;
using JavaResolver.Class.Code;
using JavaResolver.Class.Metadata.Attributes;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Compression;
using TIPatcher.Loggers;

using static TIPatcher.Constants;

namespace TIPatcher.Patchers
{
    public class DocfwPatcher(ILogger logger) : IPatcher
    {
        // constants

        private static string _classPath => Path.Join("com", "ti", "et", "phoenix", "jni", "ApplWrapper.class");


        private readonly static Dictionary<string, bool> _jars = new()
        {
            ["navbackend.jar"] = false,
            ["pxconnect.jar"] = false,
            ["docfw.jar"] = true
        };
        private readonly string _tempDirPath = Directory.CreateTempSubdirectory().ToString();
        private static string[] _fieldsToPatch => ["isLicenseCheckEnabled", "isVerificationEnabled"];

        // properties
        public string OutputDir { set; get; } = AppContext.BaseDirectory;

        public string Name
            => "Patch docfw.jar";

        public string Info
            =>
            """
            - Permanently patches the application binary directly, so it skips license checking.
            - TI application must NOT be updated after patching!
            - Requires administrator privileges!
            - Works on all 4 variants:
                * TI-Nspire CX Student Software
                * TI-Nspire CX CAS Student Software
                * TI-Nspire CX Teacher Software
                * TI-Nspire CX CAS Teacher Software
            """;

        public bool IsEligible => OperatingSystem.IsWindows() || OperatingSystem.IsLinux();

        public bool Patch()
        {

            TiModel[] eligible = [.. TiModels.Where(m => Path.Exists(m.TiPath) && m.SupportedMethods.HasFlag(TiModel.Method.Docfw))];

            if (eligible.Length == 0)
            {
                logger.Error("TI Student/Teacher software not installed, or patching method does not work for the installed software!");

                return false;
            }

            foreach (TiModel model in eligible)
            {
                logger.Info($"Starting patch for {model.TiName}...");

                if (!Directory.Exists(OutputDir))
                {
                    logger.Log("Output directory doesn't exist! Making directory...");
                    Directory.CreateDirectory(OutputDir);
                }

                foreach (var (jar, patchClass) in _jars)
                {
                    string tempJarPath = Path.Join(_tempDirPath, model.TiName, jar);
                    PatchJar(jar, model.TiLibPath, tempJarPath, patchClass);
                }

                logger.Log("Created patched jar");
                logger.Info("Patching completed.");


                if (Path.Exists(model.TiLibPath))
                {
                    logger.Log($"Do you want to copy the patched file automatically to {model.TiLibPath}?");
                    if (OperatingSystem.IsWindows())
                    {
                        logger.Log("This will require administrator privileges.");
                    }

                    if (logger.Confirm("Copy?"))
                    {
                        foreach (Process process in Process.GetProcessesByName(model.TiName))
                        {
                            logger.Log(model.TiName + " is running! Stopping " + model.TiExeName);

                            try
                            {
                                process.Kill();
                                process.WaitForExit();
                                logger.Log("Successfully killed " + model.TiExeName);
                            }
                            catch
                            {
                                logger.Error("Failed to kill " + model.TiExeName + "!");
                            }
                        }


                        if (OperatingSystem.IsLinux())
                        {
                            logger.Log("Linux detected!");

                            try
                            {
                                foreach (var (jar, _) in _jars)
                                {
                                    File.Copy(
                                    Path.Join(OutputDir, jar),
                                    Path.Join(model.TiLibPath, jar),
                                    overwrite: true
                                );
                                }

                                logger.Log("Patched successfully!");



                                if (logger.Confirm("Do you want to launch " + model.TiExeName + "?"))
                                {
                                    if (File.Exists(Path.Join(model.TiPath, model.TiExeName)))
                                    {
                                        logger.Log("Starting " + model.TiExeName);

                                        ProcessStartInfo tiPSI = new("wine")
                                        {
                                            Arguments = $"\"{Path.Join(model.TiPath, model.TiExeName)}\""
                                        };

                                        try
                                        {
                                            Process? tiProcess = Process.Start(tiPSI);
                                        }
                                        catch
                                        {
                                            logger.Error("Failed to start " + model.TiExeName + "!");
                                            logger.Error("This may be due to your Wine configuration");
                                            return false;
                                        }
                                    }
                                }
                            }
                            catch (DirectoryNotFoundException)
                            {
                                logger.Error("Directory not found (Wine)");
                                logger.Error("Make sure you are not using Wine installed via Flatpak!");
                                return false;
                            }
                            catch (Exception ex)
                            {
                                logger.Error($"An error occurred while copying the file: {ex.Message}");
                                return false;
                            }
                        }
                        else if (OperatingSystem.IsWindows())
                        {


                            try
                            {
                                var copies = string.Join(" && ", _jars.Select(jar =>
    $"copy /Y \"{Path.Join(OutputDir, jar.Key)}\" \"{model.TiLibPath}\""));

                                ProcessStartInfo psi = new()
                                {
                                    FileName = "cmd.exe",
                                    Arguments = $"/c {copies}",
                                    Verb = "runas",          // still one UAC prompt
                                    UseShellExecute = true
                                };

                                Process? p = Process.Start(psi);
                                p?.WaitForExit();
                                if (p?.ExitCode == 0)
                                {
                                    logger.Log("Copying successful!");
                                    logger.Warning($"Do NOT update {model.TiName}!");
                                    logger.Info("You may see ! symbols in the ribbon or other locations. This does not affect the program at all.");



                                    if (logger.Confirm("Do you want to launch " + model.TiName + "?"))
                                    {
                                        if (File.Exists(Path.Join(model.TiPath, model.TiExeName)))
                                        {
                                            logger.Log("Starting " + model.TiExeName);

                                            ProcessStartInfo tiPSI = new(Path.Join(model.TiPath, model.TiExeName));
                                            try
                                            {
                                                Process? tiProcess = Process.Start(tiPSI);
                                            }
                                            catch
                                            {
                                                logger.Error("Failed to start " + model.TiExeName + "!");
                                                return false;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    logger.Error($"Copy failed. Exit code is {p?.ExitCode}");
                                    return false;
                                }
                            }
                            catch (Win32Exception)
                            {
                                logger.Error("UAC is required to copy to the TI directory, as it is write-protected!");
                                return false;
                            }
                        }
                    }
                    else
                    {
                        logger.Log($"Patched jar files are in {OutputDir}.");
                        logger.Log($"Copy it to {model.TiLibPath}, overwriting the existing jar files");
                    }
                }
            }
            return true;
        }

        private void PatchJar(string jarName, string libPath, string tempJarPath, bool patchClass)
        {
            string pathToJar = Path.Join(libPath, jarName);

            if (!File.Exists(pathToJar))
            {
                return;
            }

            logger.Log($"Using temporary directory {tempJarPath}");

            Directory.CreateDirectory(tempJarPath);
            logger.Log($"Created temporary directory {tempJarPath}");


            ZipFile.ExtractToDirectory(pathToJar, tempJarPath);

            if (File.Exists(Path.Join(tempJarPath, "META-INF", "TI.RSA")))
            {
                File.Delete(Path.Join(tempJarPath, "META-INF", "TI.RSA"));
            }
            if (File.Exists(Path.Join(tempJarPath, "META-INF", "TI.SF")))
            {
                File.Delete(Path.Join(tempJarPath, "META-INF", "TI.SF"));
            }
            logger.Log("Removed signatures");

            if (patchClass)
            {


                var classFile = JavaClassFile.FromFile(Path.Join(tempJarPath, _classPath));

                ByteOpCode opCode0 = ByteOpCodes.IConst_0;
                ByteOpCode opCodeRet = ByteOpCodes.IReturn;

                foreach (var field in classFile.Methods)
                {
                    string methodName = classFile.ConstantPool.ResolveString(field.NameIndex);
                    if (_fieldsToPatch.Contains(methodName))
                    {
                        logger.Log("Patching " + methodName);


                        var codeAttrib = field.Attributes.First(a => classFile.ConstantPool.ResolveString(a.NameIndex) == CodeAttribute.AttributeName);

                        var contents = CodeAttribute.FromReader(new MemoryBigEndianReader(codeAttrib.Contents));

                        using (var stream = new MemoryStream())
                        {
                            var writer = new BigEndianStreamWriter(stream);
                            var asm = new ByteCodeAssembler(writer);

                            asm.Write(new ByteCodeInstruction(opCode0));
                            asm.Write(new ByteCodeInstruction(opCodeRet));

                            contents.Code = stream.ToArray();
                        }

                        using (var attribStream = new MemoryStream())
                        {
                            var writer = new BigEndianStreamWriter(attribStream);
                            writer.Write((ushort)contents.MaxStack);
                            writer.Write((ushort)contents.MaxLocals);
                            writer.Write((uint)contents.Code.Length);
                            writer.Write(contents.Code);
                            writer.Write((ushort)0);
                            writer.Write((ushort)0);
                            codeAttrib.Contents = attribStream.ToArray();
                        }
                    }
                }

                using var patched = File.Create(Path.Join(tempJarPath, _classPath));
                classFile.Write(patched);
            }

            if (File.Exists(Path.Join(OutputDir, jarName)))
            {
                File.Delete(Path.Join(OutputDir, jarName));
            }

            ZipFile.CreateFromDirectory(tempJarPath, Path.Join(OutputDir, jarName));
        }
    }
}
