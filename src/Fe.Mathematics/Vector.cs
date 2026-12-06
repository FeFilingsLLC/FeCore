using Fe.Utilities;
using System;
using System.Security.Cryptography;

namespace Fe.Mathematics
{
    public class Vector
    {
        #region Members
        private double[] _values;
        #endregion

        #region Properties
        public int Length => _values.Length;
        public double Magnitude
        {
            get
            {
                if (Length == 0)
                    throw new Exception("No magnitude for vector of length zero");

                double sum = 0.0;
                foreach (double v in _values)
                    sum += (v * v);

                return Math.Sqrt(sum);
            }
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Construct a vector with
        ///  a defined length
        /// </summary>
        public Vector(int length, bool randomizeVector = false)
        {
            // Create the values array
            _values = new double[length];

            // Initialize values array
            if (randomizeVector)
                InitializeValuesArray();
        }

        /// <summary>
        /// Copy constructor
        /// </summary>
        public Vector(Vector a) : this(a.Length, false)
        {
            for (int i = 0; i < _values.Length; i++)
                _values[i] = a._values[i];
        }

        private Vector(Vector left, Vector right, double temperature, double min, double max, bool smooth = false)
        {
            _values = RNG.Mix(left._values, right._values, temperature, min, max, smooth);
        }

        private Vector(Vector source, double temperature, double min, double max, bool smooth = false)
        {
            _values = RNG.Jitter(source._values, temperature, min, max, smooth);
        }
        #endregion

        #region Methods

        #region Public
        /// <summary>
        /// Generate an new randomized vector
        /// </summary>
        public static Vector GenerateRandomVector(int length, double lowerBound, double upperBound)
        {
            // Check bounds
            if (lowerBound > upperBound)
                throw new Exception("Impossible bounds in random vector generation");
            
            // Range of the bounds
            double range = upperBound - lowerBound;

            // Create new randomized vector
            Vector newVector = new Vector(length, true);

            // Scale by the range
            newVector = newVector * range;

            // Shift by the lower bound
            newVector = newVector + lowerBound;

            // Return the resulting vector
            return newVector;
        }

        public static bool operator>(Vector a, Vector b)
        {
            return a.Magnitude > b.Magnitude;
        }

        public static bool operator<(Vector a, Vector b)
        {
            return a.Magnitude < b.Magnitude;
        }

        /// <summary>
        /// Addition operator
        ///  between a vector and an integer scalar
        /// </summary>
        public static Vector operator+(Vector a, int scalar)
        {
            // Resulting vector
            Vector res = new Vector(a.Length, false);
            
            // Initialize the values array
            res._values = new double[a.Length];

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] + scalar;

            // Return the result
            return res;
        }

        /// <summary>
        /// Addition operator
        ///  between a vector and a double scalar
        /// </summary>
        public static Vector operator +(Vector a, double scalar)
        {
            // Resulting vector
            Vector res = new Vector(a.Length, false);

            // Initialize the values array
            res._values = new double[a.Length];

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] + scalar;

            // Return the result
            return res;
        }

        public static Vector operator +(Vector a, Vector b)
        {
            // Check the dimensions
            if (a.Length != b.Length)
                throw new Exception("Mistmatched dimensions for vector addition");

            // Resulting vector
            Vector res = new Vector(a.Length, false);

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] + b._values[i];

            // Return the result
            return res;
        }

        /// <summary>
        /// Subtraction operator
        ///  between a vector and an integer scalar
        /// </summary>
        public static Vector operator -(Vector a, int scalar)
        {
            // Resulting vector
            Vector res = new Vector(a.Length, false);

            // Initialize the values array
            res._values = new double[a.Length];

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] - scalar;

            // Return the result
            return res;
        }

        /// <summary>
        /// Subtraction operator
        ///  between a vector and a double scalar
        /// </summary>
        public static Vector operator -(Vector a, double scalar)
        {
            // Resulting vector
            Vector res = new Vector(a.Length, false);

            // Initialize the values array
            res._values = new double[a.Length];

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] - scalar;

            // Return the result
            return res;
        }

        public static Vector operator -(Vector a, Vector b)
        {
            // Check the dimensions
            if (a.Length != b.Length)
                throw new Exception("Mistmatched dimensions for vector subtraction");

            // Resulting vector
            Vector res = new Vector(a.Length, false);

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] - b._values[i];

            // Return the result
            return res;
        }

        /// <summary>
        /// Multiplication operator
        ///  between a vector and an integer scalar
        /// </summary>
        public static Vector operator *(Vector a, int scalar)
        {
            // Resulting vector
            Vector res = new Vector(a.Length, false);

            // Initialize the values array
            res._values = new double[a.Length];

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] * scalar;

            // Return the result
            return res;
        }

        /// <summary>
        /// Multiplication operator
        ///  between a vector and a double scalar
        /// </summary>
        public static Vector operator *(Vector a, double scalar)
        {
            // Resulting vector
            Vector res = new Vector(a.Length, false);

            // Initialize the values array
            res._values = new double[a.Length];

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] * scalar;

            // Return the result
            return res;
        }

        public static Vector operator *(Vector v, Matrix m)
        {
            Vector res = new Vector(m.M);

            for (int i = 0; i < m.M; i++)
            {
                res[i] = 0;

                for (int j = 0; j < m.N; j++)
                    res[i] += v[j] * m[i, j];
            }

            return res;
        }

        /// <summary>
        /// Division operator
        ///  between a vector and an integer scalar
        /// </summary>
        public static Vector operator /(Vector a, int scalar)
        {
            if (scalar == 0m)
                throw new Exception("Division by zero in vector division operation");

            // Resulting vector
            Vector res = new Vector(a.Length, false);

            // Initialize the values array
            res._values = new double[a.Length];

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] / scalar;

            // Return the result
            return res;
        }

        /// <summary>
        /// Division operator
        ///  between a vector and a double scalar
        /// </summary>
        public static Vector operator /(Vector a, double scalar)
        {
            if (scalar == 0)
                throw new Exception("Division by zero in vector division operation");

            // Resulting vector
            Vector res = new Vector(a.Length, false);

            // Initialize the values array
            res._values = new double[a.Length];

            // Iterate over the values in
            //  the source vector's array
            for (int i = 0; i < res.Length; i++)
                res._values[i] = a._values[i] / scalar;

            // Return the result
            return res;
        }

        /// <summary>
        /// Vector dot product
        /// </summary>
        public static double operator *(Vector a, Vector b)
        {
            // Check the dimensions
            if (a.Length != b.Length)
                throw new Exception("Mistmatched dimensions for vector dot product");

            // Resulting vector
            double res = 0;

            // Iterate over the values in
            //  the source vectors' arrays
            for (int i = 0; i < a.Length; i++)
                res += a._values[i] * b._values[i];

            // Return the result
            return res;
        }

        public static Matrix OuterProduct(Vector a, Vector b)
        {
            Matrix res = new Matrix(a.Length, b.Length);

            for (int i = 0; i < a.Length; i++)
                for (int j = 0; j < b.Length; j++)
                    res[i, j] = a[i] * b[j];

            return res;
        }

        public static Vector Mix(Vector left, Vector right, double temperature, double min, double max, bool smooth = false)
        {
            return new Vector(left, right, temperature, min, max, smooth);
        }

        public static Vector Jitter(Vector source, double temperature, double min, double max, bool smooth = false)
        {
            return new Vector(source, temperature, min, max, smooth);
        }

        /// <summary>
        /// Indexing operator
        /// </summary>
        public double this[int index]
        {
            get => _values[index];
            set => _values[index] = value;
        }
        #endregion

        #region Protected

        #endregion

        #region Private
        /// <summary>
        /// Initialize the values array
        ///  to a specific value
        /// </summary>
        private void InitializeValuesArray()
        {
            // Random number generator
            Random rng = new Random();

            for (int i = 0; i < Length; i++)
                _values[i] = rng.NextDouble();
        }
        #endregion

        #endregion
    }
}
