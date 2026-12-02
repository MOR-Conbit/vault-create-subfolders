/* Modified from Autodesk Vault API code samples, original notice below:
/*=====================================================================
  
  This file is part of the Autodesk Vault API Code Samples.

  Copyright (C) Autodesk Inc.  All rights reserved.

THIS CODE AND INFORMATION ARE PROVIDED "AS IS" WITHOUT WARRANTY OF ANY
KIND, EITHER EXPRESSED OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE
IMPLIED WARRANTIES OF MERCHANTABILITY AND/OR FITNESS FOR A
PARTICULAR PURPOSE.
=====================================================================*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace CONBIT.CreateProjectFolder
{
    [XmlRoot("settings")]
    public class Settings
    {
        [XmlElement("StandardStructureRoot")]
        public string StandardStructureRoot = @"C:\ExampleRoot";

        public static Settings Load()
        {
            string folder = Util.GetAssemblyPath();
            foreach (string name in new[] { "Settings.local.xml", "Settings.xml" })
            {
                string path = Path.Combine(folder, name);
                if (File.Exists(path))
                {
                    using (var reader = new StreamReader(path))
                        return (Settings)new XmlSerializer(typeof(Settings)).Deserialize(reader);
                }
            }
            return new Settings(); // falls back to the placeholder
        }
    }

}
