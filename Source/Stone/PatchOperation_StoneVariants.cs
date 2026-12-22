using System;
using System.Collections.Generic;
using System.Xml;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>
    /// Adds one machine def for every stone block type besides granite, which is the XML def itself.
    /// Runs while the game's defs are still one XML document, so blueprints, frames and icons are then
    /// made by the game as for any def. Finding no other stone is not an error.
    /// </summary>
    public class PatchOperation_StoneVariants : PatchOperation
    {
        private const string MachineDefName = "AGM_GachaMachine";
        private const string WorkGiverName = "AGM_OperateGachaMachine";
        private const string BaseStone = "BlocksGranite";
        private const string StoneCategory = "StoneBlocks";

        protected override bool ApplyWorker(XmlDocument xml)
        {
            XmlElement root = xml.DocumentElement;
            var things = new List<XmlElement>();
            var categories = new List<XmlElement>();
            foreach (XmlNode node in root.ChildNodes)
            {
                if (node is XmlElement element)
                {
                    if (element.Name == "ThingDef")
                    {
                        things.Add(element);
                    }
                    else if (element.Name == "ThingCategoryDef")
                    {
                        categories.Add(element);
                    }
                }
            }

            XmlElement machine = things.Find(t => Text(t, "defName") == MachineDefName);
            XmlElement baseCost = machine?["costList"];
            if (baseCost?[BaseStone] == null)
            {
                return true;
            }

            var thingParents = new Parents(things);
            HashSet<string> stoneCategories = CategoriesUnderStoneBlocks(categories);
            XmlNode billGivers = root.SelectSingleNode("WorkGiverDef[defName=\"" + WorkGiverName + "\"]/fixedBillGiverDefs");

            // A repeated defName is used once; the last def is the one the game keeps.
            var stones = new Dictionary<string, XmlElement>();
            var order = new List<string>();
            foreach (XmlElement thing in things)
            {
                string defName = Text(thing, "defName");
                if (defName == null || defName == BaseStone || IsAbstract(thing) || !IsStoneBlock(thing, thingParents, stoneCategories))
                {
                    continue;
                }

                if (!stones.ContainsKey(defName))
                {
                    order.Add(defName);
                }

                stones[defName] = thing;
            }

            foreach (string stoneName in order)
            {
                XmlElement stone = stones[stoneName];
                string variantName = MachineDefName + "_" + stoneName;

                XmlElement variant = xml.CreateElement("ThingDef");
                variant.SetAttribute("ParentName", MachineDefName);
                CopyRequirements(stone, variant);
                AppendText(variant, "defName", variantName);
                AppendText(variant, "label", "gacha machine (" + (InheritedText(stone, "label", thingParents) ?? stoneName) + ")");

                XmlElement cost = xml.CreateElement("costList");
                cost.SetAttribute("Inherit", "False");
                foreach (XmlNode line in baseCost.ChildNodes)
                {
                    if (line is XmlElement item)
                    {
                        AppendText(cost, item.Name == BaseStone ? stoneName : item.Name, item.InnerText);
                    }
                }

                variant.AppendChild(cost);
                root.AppendChild(variant);

                if (billGivers != null)
                {
                    XmlElement li = xml.CreateElement("li");
                    li.InnerText = variantName;
                    CopyRequirements(stone, li);
                    billGivers.AppendChild(li);
                }
            }

            return true;
        }

        private static bool IsStoneBlock(XmlElement thing, Parents parents, HashSet<string> stoneCategories)
        {
            // List entries add up along the parent chain, until a def says not to inherit.
            foreach (XmlElement def in parents.ChainOf(thing))
            {
                XmlElement list = def["thingCategories"];
                if (list == null)
                {
                    continue;
                }

                foreach (XmlNode entry in list.ChildNodes)
                {
                    if (entry is XmlElement && stoneCategories.Contains(entry.InnerText.Trim()))
                    {
                        return true;
                    }
                }

                if (string.Equals(list.GetAttribute("Inherit"), "False", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            return false;
        }

        private static HashSet<string> CategoriesUnderStoneBlocks(List<XmlElement> categories)
        {
            var parents = new Parents(categories);
            var found = new HashSet<string> { StoneCategory };
            bool added = true;
            while (added)
            {
                added = false;
                foreach (XmlElement category in categories)
                {
                    string defName = Text(category, "defName");
                    string parent = InheritedText(category, "parent", parents);
                    if (defName != null && parent != null && found.Contains(parent) && found.Add(defName))
                    {
                        added = true;
                    }
                }
            }

            return found;
        }

        private static string InheritedText(XmlElement def, string field, Parents parents)
        {
            foreach (XmlElement node in parents.ChainOf(def))
            {
                string text = Text(node, field);
                if (text != null)
                {
                    return text;
                }
            }

            return null;
        }

        private static string Text(XmlElement def, string field) => def[field]?.InnerText.Trim();

        private static bool IsAbstract(XmlElement def) => string.Equals(def.GetAttribute("Abstract"), "True", StringComparison.OrdinalIgnoreCase);

        private static void CopyRequirements(XmlElement from, XmlElement to)
        {
            foreach (string attribute in new[] { "MayRequire", "MayRequireAnyOf" })
            {
                if (from.HasAttribute(attribute))
                {
                    to.SetAttribute(attribute, from.GetAttribute(attribute));
                }
            }
        }

        private static void AppendText(XmlElement parent, string name, string text)
        {
            XmlElement child = parent.OwnerDocument.CreateElement(name);
            child.InnerText = text;
            parent.AppendChild(child);
        }

        /// <summary>Follows ParentName through the unresolved XML.</summary>
        private class Parents
        {
            private readonly Dictionary<string, List<int>> named = new Dictionary<string, List<int>>();
            private readonly Dictionary<XmlElement, int> positions = new Dictionary<XmlElement, int>();
            private readonly List<XmlElement> defs;

            public Parents(List<XmlElement> defs)
            {
                this.defs = defs;
                for (int i = 0; i < defs.Count; i++)
                {
                    positions[defs[i]] = i;
                    string name = defs[i].GetAttribute("Name");
                    if (name.Length > 0)
                    {
                        if (!named.TryGetValue(name, out List<int> list))
                        {
                            named[name] = list = new List<int>();
                        }

                        list.Add(i);
                    }
                }
            }

            /// <summary>The def itself, then its parent, grandparent and so on.</summary>
            public IEnumerable<XmlElement> ChainOf(XmlElement def)
            {
                var seen = new HashSet<XmlElement>();
                while (def != null && seen.Add(def))
                {
                    yield return def;
                    def = ParentOf(def);
                }
            }

            // The nearest earlier def of that name (earlier in the document means loaded earlier),
            // otherwise the first one anywhere.
            private XmlElement ParentOf(XmlElement def)
            {
                if (!named.TryGetValue(def.GetAttribute("ParentName"), out List<int> list))
                {
                    return null;
                }

                int position = positions[def];
                int best = list[0];
                foreach (int i in list)
                {
                    if (i < position)
                    {
                        best = i;
                    }
                }

                return defs[best];
            }
        }
    }
}
