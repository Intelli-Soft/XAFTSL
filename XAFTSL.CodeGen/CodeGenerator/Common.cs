//-----------------------------------------------------------------------
// <copyright file="Common.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace XAFTSL.CodeGen.CodeGenerator
{
    public static class Common
    {
        private static IEnumerable<LocalizationNaming> GetLocalizationNaming(Interfaces.INode nodeData, string parentGroupName)
        {
            string currentGroupName = string.IsNullOrEmpty(parentGroupName)
                ? nodeData.NodeName.Trim()
                : $@"{parentGroupName}\{nodeData.NodeName}".Trim();

            if (nodeData.NodeData != null)
            {
                foreach (Interfaces.INodeData locPropertyName in nodeData.NodeData)
                {
                    if (locPropertyName.IsAllowedToExport)
                    {
                        yield return new LocalizationNaming
                        {
                            GroupName = currentGroupName,
                            PropertyName = locPropertyName.PropertyName
                        };
                    }
                }
            }

            foreach (Interfaces.INode locGroupNode in nodeData.ChildNodes)
            {
                foreach (var locDescendant in GetLocalizationNaming(locGroupNode, currentGroupName))
                {
                    yield return locDescendant;
                }
            }
        }

        internal static List<LocalizationNaming> GetNames(List<Interfaces.INode> data)
        {
            List<LocalizationNaming> locReturnList = new();

            foreach (Interfaces.INode locNode in data)
            {
                locReturnList.AddRange(GetLocalizationNaming(locNode, string.Empty));
            }

            return locReturnList;
        }
    }
}
