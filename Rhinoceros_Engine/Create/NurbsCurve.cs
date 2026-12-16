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
using System.ComponentModel;
using BH.oM.Base.Attributes;
using Rhino.Geometry;

namespace BH.Engine.Adapters.Rhinoceros
{
    public static partial class Create
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [Description("Creates a random Rhino NurbsCurve using the provided Random instance.")]
        [Input("random", "The Random instance used to generate coordinate values and curve degree.")]
        [Output("nurbsCurve", "A random Rhino NurbsCurve with 10 control points and a degree between 3 and 5.")]
        public static NurbsCurve RandomNurbsCurve(Random random)
        {
            List<Point3d> points = RandomPoint3dList(random);
            return NurbsCurve.Create(false, random.Next(3, 6), points);
        }

        /***************************************************/

        [Description("Creates a random Rhino NurbsCurve using a seed value.")]
        [Input("seed", "Seed value for the Random instance. Defaults to 0.")]
        [Output("nurbsCurve", "A random Rhino NurbsCurve with 10 control points and a degree between 3 and 5.")]
        public static NurbsCurve RandomNurbsCurve(int seed = 0)
        {
            return RandomNurbsCurve(new Random(seed));
        }

        /***************************************************/
    }
}








