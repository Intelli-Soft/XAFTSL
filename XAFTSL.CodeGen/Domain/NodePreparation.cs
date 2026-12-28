//-----------------------------------------------------------------------
// <copyright file="NodePreparation.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Xml.Linq;
using XAFTSL.CodeGen.Interfaces;

namespace XAFTSL.CodeGen.Domain
{
    public class NodePreparation
    {
        private readonly bool myFileIsXAFMLFile;
        private readonly IEnumerable<XElement>? myNodeElements;

        public NodePreparation(string fileName)
        {
            try
            {
                var root = XElement.Load(fileName);
                myFileIsXAFMLFile = IsValidXafmlRoot(root);
                if (myFileIsXAFMLFile)
                {
                    myNodeElements = GetLocalizationElements(root);
                }
            }
            catch
            {
                myFileIsXAFMLFile = false;
            }
        }

        private NodePreparation(XElement? root)
        {
            if (root != null && IsValidXafmlRoot(root))
            {
                myFileIsXAFMLFile = true;
                myNodeElements = GetLocalizationElements(root);
            }
            else
            {
                myFileIsXAFMLFile = false;
            }
        }

        public static NodePreparation FromXml(string xmlContent)
        {
            try
            {
                var root = XElement.Parse(xmlContent);
                return new NodePreparation(root);
            }
            catch
            {
                return new NodePreparation((XElement?)null);
            }
        }

        private static bool IsValidXafmlRoot(XElement root)
        {
            return root.Name.LocalName == "Application"
                || root.Name.LocalName == Predefinitions.XAFMLLocalizationNode;
        }

        private static IEnumerable<XElement> GetLocalizationElements(XElement root)
        {
            if (root.Name.LocalName == Predefinitions.XAFMLLocalizationNode)
            {
                return new[] { root };
            }

            return root.Elements(Predefinitions.XAFMLLocalizationNode);
        }

        private static List<INodeData> GetListOfNodeData(IEnumerable<XElement> xmlNodeData)
        {
            List<INodeData> locListOfNodeData = new();
            foreach (XElement locXMLNodeData in xmlNodeData)
            {
                if (locXMLNodeData.Name.LocalName != Predefinitions.XAFMLLocalizationItem)
                    continue;

                var nameAttribute = locXMLNodeData.Attribute(Predefinitions.XAFMLLocalizationItemAttribute);
                if (nameAttribute != null && !string.IsNullOrWhiteSpace(nameAttribute.Value))
                {
                    locListOfNodeData.Add(new Context.XAFMLNodeData
                    {
                        PropertyName = nameAttribute.Value,
                        IsAllowedToExport = true
                    });
                }
            }
            return locListOfNodeData;
        }

        private static INode GetNode(XElement xmlNode)
        {
            Context.XAFMLNode locNode = new();
            var locXmlNodeGroupAttribute = xmlNode.Attribute(Predefinitions.XAFMLLocalizationGroupAttribute);

            if (locXmlNodeGroupAttribute != null)
            {
                locNode.NodeName = locXmlNodeGroupAttribute.Value;

                var items = xmlNode.Elements(Predefinitions.XAFMLLocalizationItem).ToList();
                if (items.Count > 0)
                {
                    locNode.NodeData = GetListOfNodeData(items);
                }

                foreach (XElement locNodeElement in xmlNode.Elements(Predefinitions.XAFMLLocalizationGroup))
                {
                    locNode.ChildNodes.Add(GetNode(locNodeElement));
                }
            }
            return locNode;
        }

        public List<INode> GetNodes()
        {
            List<INode> locNodes = new();
            if (myNodeElements != null)
            {
                foreach (XElement locNodeElement in myNodeElements.Elements(Predefinitions.XAFMLLocalizationGroup))
                {
                    locNodes.Add(GetNode(locNodeElement));
                }
            }

            return locNodes;
        }

        public bool FileIsXAFMLFile => myFileIsXAFMLFile;
    }
}
