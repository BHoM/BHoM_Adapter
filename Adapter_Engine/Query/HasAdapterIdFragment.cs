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

using BH.oM.Adapter;
using BH.oM.Base;
using BH.Engine.Base;
using BH.oM.Base.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;


namespace BH.Engine.Adapter
{
    public static partial class Query
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [Description("Checks whether an object has a fragment of the specified adapter ID type.")]
        [Input("iBHoMObject", "Object to check.")]
        [Input("fragmentType", "Type of adapter ID fragment to look for.")]
        [Output("hasFragment", "True if the object has a fragment of the specified type. False if the object is null.")]
        public static bool HasAdapterIdFragment(this IBHoMObject iBHoMObject, Type fragmentType)
        {
            if (iBHoMObject == null)
                return false; //Null objects don't have fragments at all!

            if(fragmentType == null)
            {
                BH.Engine.Base.Compute.RecordError("Cannot query whether the object has an adapter ID fragment if the fragment type is set to null.");
                return false;
            }

            IFragment fragment;
            iBHoMObject.Fragments.TryGetValue(fragmentType, out fragment);

            return fragment != null;
        }
    }
}








