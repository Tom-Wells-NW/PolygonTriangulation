namespace PolygonTriangulation
{
    using System;
    using System.Collections.Generic;

#if UNITY_EDITOR || UNITY_STANDALONE
    using Vertex = UnityEngine.Vector2;
#elif STRIDE_PLATFORM_WINDOWS || STRIDE_PLATFORM_WINDOWS_DESKTOP || STRIDE_PLATFORM_MONO_MOBILE || STRIDE_PLATFORM_ANDROID || STRIDE_PLATFORM_IOS
    using Vertex = Stride.Core.Mathematics.Vector2;
#else
    using Vertex = System.Numerics.Vector2;
#endif

    /// <summary>
    /// subclass container
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1653:Only one partial declaration should contain summary documentation", Justification = "This is a forked repo, no style changes at this time.")]
    public partial class PlanePolygonBuilder
    {
        /// <summary>
        /// Compare two vertices, very close vertices are considered equal.
        /// </summary>
        private class ClusterVertexComparer : IComparer<Vertex>
        {
            /// <inheritdoc/>
            public int Compare(Vertex x, Vertex y)
            {
#if UNITY_EDITOR || UNITY_STANDALONE
                var xdist = Math.Abs(x.x - y.x);
                if (xdist < epsilon)
                {
                    var ydist = Math.Abs(x.y - y.y);
                    if (ydist < epsilon)
                    {
                        return 0;
                    }

                    var xCompare = x.x.CompareTo(y.x);
                    if (xCompare != 0)
                    {
                        return xCompare;
                    }

                    if (x.y < y.y)
                    {
                        return -1;
                    }
                    else
                    {
                        return 1;
                    }
                }
                else if (x.x < y.x)
                {
                    return -1;
                }
                else
                {
                    return 1;
                }
#elif STRIDE_PLATFORM_WINDOWS || STRIDE_PLATFORM_WINDOWS_DESKTOP || STRIDE_PLATFORM_MONO_MOBILE || STRIDE_PLATFORM_ANDROID || STRIDE_PLATFORM_IOS
                var xdist = Math.Abs(x.X - y.X);
                if (xdist < epsilon)
                {
                    var ydist = Math.Abs(x.Y - y.Y);
                    if (ydist < epsilon)
                    {
                        return 0;
                    }

                    var xCompare = x.X.CompareTo(y.X);
                    if (xCompare != 0)
                    {
                        return xCompare;
                    }

                    if (x.Y < y.Y)
                    {
                        return -1;
                    }
                    else
                    {
                        return 1;
                    }
                }
                else if (x.X < y.X)
                {
                    return -1;
                }
                else
                {
                    return 1;
                }
#else
                var xdist = Math.Abs(x.X - y.X);
                if (xdist < Epsilon)
                {
                    var ydist = Math.Abs(x.Y - y.Y);
                    if (ydist < Epsilon)
                    {
                        return 0;
                    }

                    var xCompare = x.X.CompareTo(y.X);
                    if (xCompare != 0)
                    {
                        return xCompare;
                    }

                    if (x.Y < y.Y)
                    {
                        return -1;
                    }
                    else
                    {
                        return 1;
                    }
                }
                else if (x.X < y.X)
                {
                    return -1;
                }
                else
                {
                    return 1;
                }
#endif
            }
        }
    }
}
