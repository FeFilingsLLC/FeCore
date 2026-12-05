/*
 * Matrix Class
 *  - Notes:
 *     N -> rows
 *     M -> cols
 * @author Roger Johnson
 */

using Fe.Core.Interfaces;
using Fe.Core.Serialization;
using Fe.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Mathematics {
    public class Matrix : SerializableBase, ICloneable
    {
        #region Constants
        private const char DELIM = ',';
        #endregion

        #region Members
        /// <summary>
        /// Dimensions
        /// </summary>
        int _n, _m;

        /// <summary>
        /// Array of values
        /// </summary>
        private double[] _values;
        #endregion

        #region Properties
        /// <summary>
        /// Dimension N
        /// </summary>
        public int N => _n;

        /// <summary>
        /// Dimension M
        /// </summary>
        public int M => _m;

        
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public Matrix() : this(0, 0, false) { }

        private Matrix(Matrix left, Matrix right, double temperature, double min, double max, bool smooth = false)
        {
            // Check dimensions
            if (left._n != right._n || left._m != right._m)
                throw new Exception("Mismatched matrix dimensions for mixing operation");
            // Save dimensions
            _n = left._n;
            _m = left._m;

            // Initialize values array
            _values = RNG.Mix(left._values, right._values, min, max, temperature, smooth);
        }

        private Matrix(Matrix source, double temperature, double min, double max, bool smooth = false)
        {
            // Save dimensions
            _n = source._n;
            _m = source._m;

            // Initialize values array
            _values = RNG.Jitter(source._values, temperature, min, max, smooth);
        }

        /// <summary>
        /// Initialize an n x m matrix
        /// </summary>
        public Matrix(int n, int m, bool initArray = false, bool randomize = false)
        {
            // Save the dimensions
            _n = n;
            _m = m;

            // Initialize the value
            //  array
            if (initArray)
                InitializeValuesArray(0.0, randomize);
            else
                _values = new double[n*m];
        }

        /// <summary>
        /// Copy Constructor
        /// </summary>
        public Matrix(Matrix a)
        {
            // Copy the dimensions
            _n = a._n;
            _m = a._m;

            // Initialize the value
            //  array
            _values = new double[_n * _m];
            for (int i = 0; i < _n * _m; i++)
                _values[i] = a._values[i];
        }
        #endregion

        #region Methods

        #region Public
        public static Matrix GenerateRandom(int n, int m, double lowerBound, double upperBound)
        {
            // Check the bounds
            if (lowerBound > upperBound)
                throw new Exception("Bounds out of order");

            // Get the range of the bounds
            double range = upperBound - lowerBound;

            // Create a random matrix
            //  with values between 0 and 1
            Matrix randMatrix = new Matrix(n, m, true, true);

            // Scale the matrix by the range
            randMatrix = randMatrix * range;

            // Shift by the lower bound
            randMatrix = randMatrix + lowerBound;

            return randMatrix;
        }
        /// <summary>
        /// Addition operator
        ///  between two matrices
        /// </summary>
        public static Matrix operator+(Matrix a, Matrix b)
        {
            if (a._n != b._n || a._m != b._m)
                throw new Exception("Mismatched matrix dimensions for addition operation");

            Matrix res = new Matrix(a._n, a._m);

            for (int i = 0; i < a._n * a._m; i++)
                res._values[i] = a._values[i] + b._values[i];

            return res;
        }

        /// <summary>
        /// Subtraction operator
        ///  between two matrices
        /// </summary>
        public static Matrix operator -(Matrix a, Matrix b)
        {
            if (a._n != b._n || a._m != b._m)
                throw new Exception("Mismatched matrix dimensions for addition operation");

            Matrix res = new Matrix(a._n, a._m);

            for (int i = 0; i < a._n * a._m; i++)
                res._values[i] = a._values[i] - b._values[i];

            return res;
        }

        /// <summary>
        /// Addition operator
        ///  between a matrix and an integer scalar
        /// </summary>
        public static Matrix operator +(Matrix a, int scalar)
        {
            Matrix res = new Matrix(a._n, a._m);

            for (int i = 0; i < a._n * a._m; i++)
                res._values[i] = a._values[i] + scalar;

            return res;
        }

        /// <summary>
        /// Addition operator
        ///  between a matrix and a double scalar
        /// </summary>
        public static Matrix operator +(Matrix a, double scalar)
        {
            Matrix res = new Matrix(a._n, a._m);

            for (int i = 0; i < a._n * a._m; i++)
                res._values[i] = a._values[i] + scalar;

            return res;
        }

        /// <summary>
        /// Subtraction operator
        ///  between a matrix and an integer scalar
        /// </summary>
        public static Matrix operator -(Matrix a, int scalar)
        {
            Matrix res = new Matrix(a._n, a._m);

            for (int i = 0; i < a._n * a._m; i++)
                res._values[i] = a._values[i] - scalar;

            return res;
        }

        /// <summary>
        /// Subtraction operator
        ///  between a matrix and a double scalar
        /// </summary>
        public static Matrix operator -(Matrix a, double scalar)
        {
            Matrix res = new Matrix(a._n, a._m);

            for (int i = 0; i < a._n * a._m; i++)
                res._values[i] = a._values[i] - scalar;

            return res;
        }

        /// <summary>
        /// Multiplication operator
        ///  between a matrix and an integer scalar
        /// </summary>
        public static Matrix operator *(Matrix a, int scalar)
        {
            Matrix res = new Matrix(a._n, a._m);

            for (int i = 0; i < a._n * a._m; i++)
                res._values[i] = a._values[i] * scalar;

            return res;
        }

        /// <summary>
        /// Multiplication operator
        ///  between a matrix and a double scalar
        /// </summary>
        public static Matrix operator *(Matrix a, double scalar)
        {
            Matrix res = new Matrix(a._n, a._m);

            for (int i = 0; i < a._n * a._m; i++)
                res._values[i] = a._values[i] * scalar;

            return res;
        }

        /// <summary>
        /// Multiplication operator
        ///  between two matrices
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Matrix operator *(Matrix a, Matrix b)
        {
            // Dimensions must be compatible
            if (a._n != b._m)
                throw new Exception("Mismatched dimensions for multiplication operation");

            // Create a new matrix
            Matrix res = new Matrix(b._n, a._m);

            // Iterate over rows of the
            //  resulting matrix
            for (int m = 0; m < res._m; m++)
            {

                // Iterate over cols of the
                //  resulting matrix
                for (int n = 0; n < res._n; n++)
                {
                    // Summation
                    double sum = 0;

                    // Iterate over common vector
                    for (int i = 0; i < a._n; i++)
                        sum += a[i, m] * b[n, i];

                    // Set sum value into res matrix
                    res[n, m] = sum;
                }
            }
         
            // Return the resulting
            //  matrix
            return res;
        }

        public static implicit operator Vector(Matrix a)
        {
            // Matrix must be one dimensional
            if (a._n != 1 && a._m != 1)
                throw new Exception("Cannot implicity convert a two dimensional matrix to vector");

            // Relative axis
            bool isOnCol = a._n != 1;

            // New vector
            Vector newVec = new Vector(isOnCol ? a._n : a._m);

            // Long axis is columns
            if (isOnCol)
                for (int i = 0; i < a._n;)
                    newVec[i] = a[i, 1];

            // Long axis is rows
            else
                for (int i = 0; i < a._n;)
                    newVec[i] = a[1, i];

            // Return new vector
            return newVec;
        }

        /// <summary>
        /// Randomize a given matrix
        ///  by a rate from zero to one
        /// </summary>
        public static Matrix RandomizeMatrix(Matrix source, double rate)
        {
            // Call the copy constructor
            Matrix newMatrix = new Matrix(source);

            // Iterate through matrix
            //  and modulate the value
            //  but a random amount
            for (int i = 0; i < newMatrix._values.Length; i++)
                newMatrix._values[i] = newMatrix._values[i] * Utility.Uniform(0.0, rate);

            return newMatrix;
        }

        public static Matrix Mix(Matrix left, Matrix right, double temperature, double min, double max, bool smooth = false)
        {
            return new Matrix(left, right, temperature, min, max, smooth);
        }

        public static Matrix Jitter(Matrix source, double temperature, double min, double max, bool smooth = false)
        {
            return new Matrix(source, temperature, min, max, smooth);
        }

        /// <summary>
        /// Indexing operator
        /// </summary>
        public double this[int n, int m]
        {
            get => _values[m*_n + n];
            set => _values[m*_n + n] = value;
        }

        /// <summary>
        /// Clone this matrix
        /// </summary>
        public object Clone()
        {
            // New matrix
            Matrix res = new Matrix(_n, _m);

            // Copy the values array
            _values.CopyTo(res._values, 0);

            // Return result
            return res;
        }

        /// <summary>
        /// Equals
        /// </summary>
        public override bool Equals(object obj)
        {
            // Obj non null
            if (obj == null)
                return false;

            // Obj is matrix
            if (!(obj is Matrix))
                return false;

            // Cast
            Matrix other = (Matrix) obj;

            // Check dimensions
            if (other._n != _n) return false;
            if (other._m != _m) return false;

            // Check values
            for (int i = 0; i < _values.Length; i++)
                if (_values[i] != other._values[i]) return false;

            // Equal
            return true;
        }

        public override int GetHashCode()
        {
            int hash = 0;

            foreach (double val in _values)
                hash += val.GetHashCode();

            hash += _m.GetHashCode();
            hash += _n.GetHashCode();

            return hash.GetHashCode();
        }
        #endregion

        #region Protected

        #endregion

        #region Private
        /// <summary>
        /// Initialize the values array to zeros
        /// </summary>
        private void InitializeValuesArray(double value = 0, bool randomizeArray = false)
        {
            Random rng = new Random();

            _values = new double[_n * _m];
            if (!randomizeArray)
                for (int i = 0; i < _n * _m; i++)
                    _values[i] = value;
            else
                for (int i = 0; i < _n * _m; i++)
                    _values[i] = (double) rng.NextDouble();
        }
        #endregion

        #region Abstract
        /// <summary>
        /// Deserialize input string into
        ///  this instance
        /// </summary>
        protected override bool _deserialize(string input)
        {
            string[] parts = input.Split(DELIM);

            if (parts.Length < 3)
                throw new Exception($"Serial input has less than three parts: {input}");

            _n = int.Parse(parts[0]);
            _m = int.Parse(parts[1]);

            _values = new double[_n * _m];

            for (int i = 0; i < _values.Length; i++)
                _values[i] = double.Parse(parts[i+2]);

            return true;
        }

        /// <summary>
        /// Get the serialized output
        ///  TODO : Make this cacheable
        /// </summary>
        protected override bool _getSerializedOutput(out string output)
        {
            StringBuilder bldr = new StringBuilder();

            bldr.Append(N).Append(DELIM);
            bldr.Append(M).Append(DELIM);

            int i;
            for (i = 0; i<_values.Length - 1; i++)
                bldr.Append(_values[i]).Append(DELIM);

            bldr.Append(_values[i]);

            output = bldr.ToString();

            return true;
        }
        #endregion

        #endregion
    }
}
