using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Status.DataConnector.DataSources.SimulationDataProvider.Common;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{

    public class RandomIntArrayDataItem : SimulatedItem
    {

        public int[] Numbers = new int[5];
        public int[,] DimensionalNums = new int[5, 2];

        private bool _multiDimensional;
        private int _defaultIndex;

        private int _minimum = 0;
        private int _maximum = 0;

        [ConfigurablePropertyAttr]
        public int Minimum { get { return _minimum; } set { _minimum = value; } }
        [ConfigurablePropertyAttr]
        public int Maximum { get { return _maximum; } set { _maximum = value; } }
        [ConfigurablePropertyAttr]
        public bool MultiDimensional { get { return _multiDimensional; } set { _multiDimensional = value; } }

        public RandomIntArrayDataItem(string displayName, string browseName, int min, int max, int defaultIndex = 0, bool multiDimensional = false)
            : base(displayName, browseName)
        {
            _defaultIndex = defaultIndex;
            _multiDimensional = multiDimensional;
            _minimum = min;
            _maximum = max;

            if (multiDimensional)
            {
                PopulateMultiDimensionalArray();
            }
            else
                PopulateSingleArray();

            Properties = typeof(RandomIntArrayDataItem).GetFilteredProperties().ToArray();
        }

        public RandomIntArrayDataItem()
        {
            if (_multiDimensional)
            {
                PopulateMultiDimensionalArray();
            }
            else
                PopulateSingleArray();
        }

        // Initialize single dimension array with random numbers
        private void PopulateSingleArray()
        {
            Random rand = new Random();
            for(int i = 0; i < Numbers.Length; ++i)
            {
                // min and max need to be configurable
                Numbers[i] = rand.Next(Minimum, Maximum);
            }
        }

        // Initialize two dimensional array with random numbers
        private void PopulateMultiDimensionalArray()
        {
            Random rand = new Random();
            for(int i = 0; i < (DimensionalNums.Length / 2); ++i)
            {
                DimensionalNums[i, 0] = rand.Next(Minimum, Maximum);
            }

            for(int i = 0; i < (DimensionalNums.Length / 2); ++i)
            {
                DimensionalNums[i, 1] = rand.Next(Minimum, Maximum);
            }
        }


        public override void UpdateData()
        {
            base.UpdateData();

            Random rand = new Random();
            if (!_multiDimensional)
            {
                for (int i = 0; i < Numbers.Length; ++i)
                {
                    Numbers[i] = rand.Next(Minimum, Maximum);
                }

                Opc.Ua.Variant[] varArray = ConvertToVariantArray(Numbers);

                Value = varArray;
            }
            else
            {
                for (int i = 0; i < (DimensionalNums.Length / 2); ++i)
                {
                    DimensionalNums[i, 0] = rand.Next(Minimum, Maximum);
                }

                for (int i = 0; i < (DimensionalNums.Length / 2); ++i)
                {
                    DimensionalNums[i, 1] = rand.Next(Minimum, Maximum);
                }

                Opc.Ua.Variant[,] varArray = ConvertToVariantArray(DimensionalNums, 2);

                Value = varArray;
            }
        }

        public Opc.Ua.Variant[] ConvertToVariantArray(int[] array)
        {
            Opc.Ua.Variant[] varArray = new Opc.Ua.Variant[array.Length];
            for (int i = 0; i < array.Length; ++i)
            {
                varArray[i] = array[i];
            }

            return varArray;
        }

        public Opc.Ua.Variant[,] ConvertToVariantArray(int[,] array, int dimensions)
        {
            Opc.Ua.Variant[,] varArray = new Opc.Ua.Variant[(array.Length / dimensions), dimensions];
            for (int i = 0; i < (array.Length / dimensions); ++i)
            {
                for (int column = 0; column < dimensions; ++column)
                {
                    varArray[i, column] = array[i, column];
                }
            }

            return varArray;
        }

    }
}