using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace ModTether.Core
{
    public enum FomodGroupType { SelectAny, SelectAll, SelectExactlyOne, SelectAtMostOne, SelectAtLeastOne }

    public enum FomodOptionType { Optional, Required, Recommended, CouldBeUsable, NotUsable }

    public class FomodItem
    {
        public string Source;
        public string Destination;
        public bool IsFolder;
        public int Priority;
        public bool AlwaysInstall;
    }

    /// <summary>A test such as "flag X is On and file Y is present".</summary>
    public class FomodCondition
    {
        public bool Any;
        public List<Func<FomodState, bool>> Tests = new List<Func<FomodState, bool>>();

        public bool IsMet(FomodState state)
        {
            if (Tests.Count == 0)
                return true;
            return Any ? Tests.Any(t => t(state)) : Tests.All(t => t(state));
        }
    }

    public class FomodState
    {
        public Dictionary<string, string> Flags = new Dictionary<string, string>();
        /// <summary>Answers Active, Inactive or Missing for a file in the Data folder.</summary>
        public Func<string, string> FileState = file => "Missing";
    }

    public class FomodOption
    {
        public string Name = "";
        public string Description = "";
        public string Image;
        public List<FomodItem> Items = new List<FomodItem>();
        public Dictionary<string, string> Flags = new Dictionary<string, string>();
        public FomodOptionType DefaultType = FomodOptionType.Optional;
        public List<KeyValuePair<FomodCondition, FomodOptionType>> TypeRules = new List<KeyValuePair<FomodCondition, FomodOptionType>>();

        public FomodOptionType TypeFor(FomodState state)
        {
            foreach (KeyValuePair<FomodCondition, FomodOptionType> rule in TypeRules)
            {
                if (rule.Key.IsMet(state))
                    return rule.Value;
            }
            return DefaultType;
        }
    }

    public class FomodGroup
    {
        public string Name = "";
        public FomodGroupType Type;
        public List<FomodOption> Options = new List<FomodOption>();
    }

    public class FomodStep
    {
        public string Name = "";
        public FomodCondition Visible = new FomodCondition();
        public List<FomodGroup> Groups = new List<FomodGroup>();
    }

    /// <summary>
    /// A mod's own installer menu (fomod/ModuleConfig.xml), the format Nexus Mod Manager, Vortex and
    /// Mod Organizer use.
    /// </summary>
    public class FomodConfig
    {
        public string ModuleName = "";
        /// <summary>Folder in the archive that all sources are relative to.</summary>
        public string Base = "";
        public FomodCondition Requirements = new FomodCondition();
        public List<FomodItem> RequiredItems = new List<FomodItem>();
        public List<FomodStep> Steps = new List<FomodStep>();
        public List<KeyValuePair<FomodCondition, List<FomodItem>>> ConditionalItems = new List<KeyValuePair<FomodCondition, List<FomodItem>>>();

        public static FomodConfig Load(string path, string basePrefix)
        {
            XElement root;
            try
            {
                root = LoadXml(path).Root;
            }
            catch (XmlException ex)
            {
                throw new ModException("This mod's installer menu is damaged and can't be read.", ex);
            }

            var config = new FomodConfig { Base = basePrefix, ModuleName = Text(root, "moduleName") };
            config.Requirements = ReadCondition(Child(root, "moduleDependencies"));
            config.RequiredItems = ReadItems(Child(root, "requiredInstallFiles"));

            XElement steps = Child(root, "installSteps");
            foreach (XElement stepXml in Ordered(steps, "installStep"))
            {
                var step = new FomodStep { Name = Attribute(stepXml, "name") };
                XElement visible = Child(stepXml, "visible");
                // Some authors wrap the test in <dependencies>, some don't; ReadCondition copes with both.
                step.Visible = ReadCondition(visible);
                foreach (XElement groupXml in Ordered(Child(stepXml, "optionalFileGroups"), "group"))
                {
                    FomodGroupType type;
                    if (!Enum.TryParse(Attribute(groupXml, "type"), true, out type))
                        type = FomodGroupType.SelectAny;
                    var group = new FomodGroup { Name = Attribute(groupXml, "name"), Type = type };
                    foreach (XElement optionXml in Ordered(Child(groupXml, "plugins"), "plugin"))
                        group.Options.Add(ReadOption(optionXml));
                    if (group.Options.Count > 0)
                        step.Groups.Add(group);
                }
                config.Steps.Add(step);
            }

            foreach (XElement pattern in Children(Child(Child(root, "conditionalFileInstalls"), "patterns"), "pattern"))
            {
                config.ConditionalItems.Add(new KeyValuePair<FomodCondition, List<FomodItem>>(
                    ReadCondition(Child(pattern, "dependencies")), ReadItems(Child(pattern, "files"))));
            }
            return config;
        }

        /// <summary>Reads fomod/info.xml into the mod's details, if it is there and readable.</summary>
        public static void ReadInfo(string path, ModEntry entry)
        {
            try
            {
                XElement root = LoadXml(path).Root;
                if (Text(root, "Name") != "") entry.Name = Text(root, "Name");
                if (Text(root, "Author") != "") entry.Author = Text(root, "Author");
                if (Text(root, "Version") != "" && string.IsNullOrEmpty(entry.Version)) entry.Version = Text(root, "Version");
                if (Text(root, "Description") != "") entry.Description = ReadmeReader.RemoveForumCodes(Text(root, "Description"));
                entry.NexusId = NexusIdFrom(root);
            }
            catch (XmlException)
            {
                // Only decoration; the mod installs fine without it.
            }
        }

        private static int NexusIdFrom(XElement root)
        {
            Match page = Regex.Match(Text(root, "Website"), @"nexusmods\.com/fallout4/mods/(\d+)", RegexOptions.IgnoreCase);
            int id;
            int.TryParse(page.Success ? page.Groups[1].Value : Text(root, "Id"), out id);
            return id;
        }

        private static XDocument LoadXml(string path)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null };
            try
            {
                using (XmlReader reader = XmlReader.Create(path, settings))
                    return XDocument.Load(reader);
            }
            catch (XmlException)
            {
                // Often the file claims to be UTF-16 but isn't. Drop the claim and try once more.
                string text = Regex.Replace(File.ReadAllText(path, Encoding.UTF8), @"^\s*<\?xml[^>]*\?>", "");
                using (XmlReader reader = XmlReader.Create(new StringReader(text.TrimStart()), settings))
                    return XDocument.Load(reader);
            }
        }

        private static FomodOption ReadOption(XElement xml)
        {
            var option = new FomodOption { Name = Attribute(xml, "name"), Description = Text(xml, "description") };
            string image = Attribute(Child(xml, "image"), "path");
            option.Image = image == "" ? null : Normalise(image);
            option.Items = ReadItems(Child(xml, "files"));
            foreach (XElement flag in Children(Child(xml, "conditionFlags"), "flag"))
                option.Flags[Attribute(flag, "name")] = flag.Value.Trim();

            XElement descriptor = Child(xml, "typeDescriptor");
            XElement dependent = Child(descriptor, "dependencyType");
            if (dependent == null)
            {
                option.DefaultType = ReadType(Child(descriptor, "type"));
                return option;
            }
            option.DefaultType = ReadType(Child(dependent, "defaultType"));
            foreach (XElement pattern in Children(Child(dependent, "patterns"), "pattern"))
            {
                option.TypeRules.Add(new KeyValuePair<FomodCondition, FomodOptionType>(
                    ReadCondition(Child(pattern, "dependencies")), ReadType(Child(pattern, "type"))));
            }
            return option;
        }

        private static FomodOptionType ReadType(XElement xml)
        {
            FomodOptionType type;
            return Enum.TryParse(Attribute(xml, "name"), true, out type) ? type : FomodOptionType.Optional;
        }

        private static FomodCondition ReadCondition(XElement xml)
        {
            var condition = new FomodCondition
            {
                Any = Attribute(xml, "operator").Equals("Or", StringComparison.OrdinalIgnoreCase)
            };
            if (xml == null)
                return condition;

            foreach (XElement test in xml.Elements())
            {
                switch (test.Name.LocalName.ToLowerInvariant())
                {
                    case "flagdependency":
                        string flag = Attribute(test, "flag");
                        string wanted = Attribute(test, "value");
                        condition.Tests.Add(state =>
                        {
                            string value;
                            return (state.Flags.TryGetValue(flag, out value) ? value : "") == wanted;
                        });
                        break;
                    case "filedependency":
                        string file = Attribute(test, "file");
                        string fileState = Attribute(test, "state");
                        condition.Tests.Add(state =>
                            state.FileState(file).Equals(fileState, StringComparison.OrdinalIgnoreCase));
                        break;
                    case "dependencies":
                        FomodCondition nested = ReadCondition(test);
                        condition.Tests.Add(nested.IsMet);
                        break;
                    // gameDependency and fommDependency ask about game and manager versions; treated as met.
                }
            }
            return condition;
        }

        private static List<FomodItem> ReadItems(XElement xml)
        {
            var items = new List<FomodItem>();
            if (xml == null)
                return items;
            foreach (XElement item in xml.Elements())
            {
                bool folder = item.Name.LocalName.Equals("folder", StringComparison.OrdinalIgnoreCase);
                if (!folder && !item.Name.LocalName.Equals("file", StringComparison.OrdinalIgnoreCase))
                    continue;

                string source = Normalise(Attribute(item, "source"));
                string destination = item.Attribute("destination") == null ? null : Attribute(item, "destination");
                if (!folder && destination != null && (destination.EndsWith("\\") || destination.EndsWith("/") || destination == ""))
                    destination += source.Substring(source.LastIndexOf('/') + 1);

                int priority;
                int.TryParse(Attribute(item, "priority"), out priority);
                string always = Attribute(item, "alwaysInstall").ToLowerInvariant();
                items.Add(new FomodItem
                {
                    Source = source,
                    Destination = Normalise(destination ?? source),
                    IsFolder = folder,
                    Priority = priority,
                    AlwaysInstall = always == "true" || always == "1"
                });
            }
            return items;
        }

        private static string Normalise(string path)
        {
            return Regex.Replace(path.Replace('\\', '/'), "/+", "/").Trim('/', ' ');
        }

        private static IEnumerable<XElement> Ordered(XElement parent, string name)
        {
            IEnumerable<XElement> children = Children(parent, name);
            switch (Attribute(parent, "order").ToLowerInvariant())
            {
                case "explicit": return children;
                case "descending": return children.OrderByDescending(c => Attribute(c, "name"), StringComparer.OrdinalIgnoreCase);
                default: return children.OrderBy(c => Attribute(c, "name"), StringComparer.OrdinalIgnoreCase);
            }
        }

        private static IEnumerable<XElement> Children(XElement parent, string name)
        {
            return parent == null
                ? Enumerable.Empty<XElement>()
                : parent.Elements().Where(e => e.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private static XElement Child(XElement parent, string name)
        {
            return Children(parent, name).FirstOrDefault();
        }

        private static string Text(XElement parent, string name)
        {
            XElement child = Child(parent, name);
            return child == null ? "" : child.Value.Trim();
        }

        private static string Attribute(XElement xml, string name)
        {
            XAttribute attribute = xml == null ? null : xml.Attribute(name);
            return attribute == null ? "" : attribute.Value;
        }
    }
}
