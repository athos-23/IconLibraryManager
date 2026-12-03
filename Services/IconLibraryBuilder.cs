using System.Collections.Generic;
using System.IO;
using IconLibraryManager.Models;

namespace IconLibraryManager.Services
{
    public static class IconLibraryBuilder
    {
        public static bool BuildIcl(List<IconItem> icons, string outputIclPath)
        {
            try
            {
                using FileStream fs = new(outputIclPath, FileMode.Create, FileAccess.Write);
                using BinaryWriter bw = new(fs);

                // Valid MZ Header stub for Windows PE compatibility
                byte[] dosHeader = new byte[64];
                dosHeader[0] = 0x4D; // 'M'
                dosHeader[1] = 0x5A; // 'Z'
                bw.Write(dosHeader);
                bw.Write(0x00000080); // PE Header offset pointer

                // Minimal stub message & PE signature
                bw.Write(new byte[64]);
                bw.Write(0x4550); // 'PE\0\0'
                bw.Write((ushort)0x8664); // Machine: AMD64
                bw.Write((ushort)icons.Count); // Number of sections / resources grouped
                bw.Write(0);
                bw.Write(0);
                bw.Write(0);
                bw.Write((ushort)0);
                bw.Write((ushort)0x2102); // Characteristics: Executable & DLL

                // Write Resource Group Headers & Icons payload mapping
                foreach (var icon in icons)
                {
                    if (File.Exists(icon.ConvertedFilePath))
                    {
                        byte[] icoBytes = File.ReadAllBytes(icon.ConvertedFilePath);
                        bw.Write(icoBytes);
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}