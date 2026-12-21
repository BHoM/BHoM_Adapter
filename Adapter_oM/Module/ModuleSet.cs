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

using System;
using System.Collections.Generic;
using BH.Engine.Base.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BH.oM.Base;
using System.ComponentModel;
using BH.oM.Base.Attributes;

namespace BH.oM.Adapter
{
    public class ModuleSet : HashSet<IAdapterModule>
    {
        [Description("Creates an empty set of adapter modules, holding at most one module of each type.")]
        [Output("moduleSet", "Empty set of adapter modules.")]
        public ModuleSet() :
            base(new TypeComparer())
        { }

        [Description("Creates a set of adapter modules from a list, keeping at most one module of each type.")]
        [Input("modules", "Adapter modules to add to the set.")]
        [Output("moduleSet", "Set of adapter modules.")]
        public ModuleSet(List<IAdapterModule> modules) : base(modules, new TypeComparer())
        { }
    }
}




