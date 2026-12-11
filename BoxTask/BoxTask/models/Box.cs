namespace BoxTask.models
{
    public class Box
    {
        #region Fields

        private double length;
        private double width;
        private double height;

        #endregion

        #region Constructors

        public Box(double length, double width, double height)
        {
            this.CheckDimentions(length, width, height);

            this.length = length;
            this.width = width;
            this.height = height;
        }

        #endregion

        #region Public Methods

        public double SurfaceArea()
        {
            return this.LateralSurfaceArea() + 2 * this.GetArea();
        }

        public double LateralSurfaceArea() => this.GetParameter() * this.height;

        public double Volume() => this.length * this.width * this.height;

        #endregion

        #region Private Methods

        private double GetParameter() => this.length * 2 + this.width * 2;

        private double GetArea() => this.length * this.width;

        private void CheckDimentions(double length, double width, double height)
        {
            this.CheckOneDimention("Length", length);
            this.CheckOneDimention("Width", width);
            this.CheckOneDimention("Height", height);
        }

        private void CheckOneDimention(string dimention, double value)
        {
            if (value <= 0)
            {
                throw new ArgumentException($"{dimention} cannot be negtive or zero.");
            }
        }

        #endregion
    }
}
