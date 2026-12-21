/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using BH.oM.Base;
using BH.Engine.Base;
using BH.oM.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using BH.oM.Adapter;
using BH.oM.Base.Attributes;

namespace BH.Engine.Adapter
{
    public static partial class Query
    {
        /***************************************************/
        /**** Push Support methods                      ****/
        /***************************************************/
        // These are support methods required by other methods in the Push process.

        [Description("Returns the dependency types for a certain object type.")]
        [Input("bhomAdapter", "Adapter whose dependency types are used.")]
        [Output("dependencyTypes", "Types that objects of type T depend on, including the dependencies of their base type and interfaces.")]
        public static List<Type> GetDependencyTypes<T>(this IBHoMAdapter bhomAdapter)
        {
            return GetDependencyTypes(bhomAdapter, typeof(T));
        }

        [Description("Returns the dependency types for a certain object type.")]
        [Input("bhomAdapter", "Adapter whose dependency types are used.")]
        [Input("type", "Type of object to get the dependency types of.")]
        [Output("dependencyTypes", "Types that objects of the given type depend on, including the dependencies of its base type and interfaces.")]
        public static List<Type> GetDependencyTypes(this IBHoMAdapter bhomAdapter, Type type)
        {
            List<Type> dependencyTypes = new List<Type>();

            if (bhomAdapter.DependencyTypes.ContainsKey(type))
                dependencyTypes.AddRange(bhomAdapter.DependencyTypes[type]);

            if (type.BaseType != null && bhomAdapter.DependencyTypes.ContainsKey(type.BaseType))
                dependencyTypes.AddRange(bhomAdapter.DependencyTypes[type.BaseType]);

            foreach (Type interType in type.GetInterfaces())
            {
                if (bhomAdapter.DependencyTypes.ContainsKey(interType))
                    dependencyTypes.AddRange(bhomAdapter.DependencyTypes[interType]);
            }

            return dependencyTypes.Distinct().ToList();
        }
    }
}







