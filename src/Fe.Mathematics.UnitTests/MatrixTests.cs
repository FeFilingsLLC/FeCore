namespace SB.Mathematics.UnitTests
{
    public class MatrixTests
    {
        [Fact]
        public void CanMultiplySquareMatrices()
        {
            // The matrices
            Matrix matA = new Matrix(3, 3);
            Matrix matB = new Matrix(3, 3);

            // Initialize Matrix A
            matA[0, 0] = 2.7;
            matA[1, 0] = 8.3;
            matA[2, 0] = 1.4;
            matA[0, 1] = 9.2;
            matA[1, 1] = 1.7;
            matA[2, 1] = 3.6;
            matA[0, 2] = 4.2;
            matA[1, 2] = 4.3;
            matA[2, 2] = 7.8;

            // Initialize Matrix B
            matB[0, 0] = 5.1;
            matB[1, 0] = 3.2;
            matB[2, 0] = 7.8;
            matB[0, 1] = 1.7;
            matB[1, 1] = 2.4;
            matB[2, 1] = 5.5;
            matB[0, 2] = 8.2;
            matB[1, 2] = 4.7;
            matB[2, 2] = 3.3;

            // Multiply the matrices
            Matrix matC = matA * matB;

            // Check the dimensions
            Assert.Equal(3, matC.N);
            Assert.Equal(3, matC.M);

            // Check the values
            Assert.InRange(matC[0, 0], 39.359, 39.361);
            Assert.InRange(matC[1, 0], 35.139, 35.141);
            Assert.InRange(matC[2, 0], 71.329, 71.331);

            Assert.InRange(matC[0, 1], 79.329, 79.331);
            Assert.InRange(matC[1, 1], 50.439, 50.441);
            Assert.InRange(matC[2, 1], 92.989, 92.991);

            Assert.InRange(matC[0, 2], 92.689, 92.691);
            Assert.InRange(matC[1, 2], 60.419, 60.421);
            Assert.InRange(matC[2, 2], 82.149, 82.151);

        }

        [Fact]
        public void CanMultiplyNonSquareMatrices()
        {
            // The matrices
            Matrix matA = new Matrix(2, 3);
            Matrix matB = new Matrix(4, 2);

            // Initialize matrix A
            matA[0, 0] = 0.0;
            matA[1, 0] = 0.1;
            matA[0, 1] = 0.2;
            matA[1, 1] = 0.3;
            matA[0, 2] = 0.4;
            matA[1, 2] = 0.5;

            // Initialize matrix B
            matB[0, 0] = 1.0;
            matB[1, 0] = 2.0;
            matB[2, 0] = 3.0;
            matB[3, 0] = 4.0;
            matB[0, 1] = 5.0;
            matB[1, 1] = 6.0;
            matB[2, 1] = 7.0;
            matB[3, 1] = 8.0;

            // Multiply
            Matrix matC = matA * matB;

            // Check dimensions
            Assert.Equal(4, matC.N);
            Assert.Equal(3, matC.M);

            // Check values
            Assert.InRange(matC[0, 0], 0.49, 0.51);
            Assert.InRange(matC[1, 0], 0.59, 0.61);
            Assert.InRange(matC[2, 0], 0.69, 0.71);
            Assert.InRange(matC[3, 0], 0.79, 0.81);

            Assert.InRange(matC[0, 1], 1.69, 1.71);
            Assert.InRange(matC[1, 1], 2.19, 2.21);
            Assert.InRange(matC[2, 1], 2.69, 2.71);
            Assert.InRange(matC[3, 1], 3.19, 3.21);

            Assert.InRange(matC[0, 2], 2.89, 2.91);
            Assert.InRange(matC[1, 2], 3.79, 3.81);
            Assert.InRange(matC[2, 2], 4.69, 4.71);
            Assert.InRange(matC[3, 2], 5.59, 5.61);

        }

        [Fact]
        public void CanMultiplyMatrixByVector()
        {
            // The operands
            Matrix mat = new Matrix(2, 3);
            Vector vec = new Vector(2);

            // Initialize matrix
            mat[0, 0] = 0.0;
            mat[1, 0] = 0.1;
            mat[0, 1] = 0.2;
            mat[1, 1] = 0.3;
            mat[0, 2] = 0.4;
            mat[1, 2] = 0.5;

            // Initialize vector
            vec[0] = .1;
            vec[1] = .2;

            // Multiply
            Vector res = mat * vec;

            // Check output
            Assert.InRange(res[0], .019, .021);
            Assert.InRange(res[1], .079, .081);
            Assert.InRange(res[2], .139, .141);

        }

        [Fact]
        public void CanCloneMatrix()
        {
            // The operands
            Matrix mat = new Matrix(2, 3);

            // Initialize matrix
            mat[0, 0] = 0.0;
            mat[1, 0] = 0.1;
            mat[0, 1] = 0.2;
            mat[1, 1] = 0.3;
            mat[0, 2] = 0.4;
            mat[1, 2] = 0.5;

            // Clone the matrix
            Matrix clone = (Matrix)mat.Clone();

            // Check equivalence
            Assert.True(clone.Equals(mat));
        }

        [Fact]
        public void CanSerializeAndDeserializeMatrix()
        {
            Random newRand = new Random();
            int xDim = newRand.Next(9) + 1;
            int yDim = newRand.Next(9) + 1;

            Matrix mat = new Matrix(xDim, yDim, true, true);

            string output = mat.SerializedOutput;

            Matrix newMat = new Matrix();
            newMat.Deserialize(output);

            Assert.True(mat.Equals(newMat));
        }
    }
}