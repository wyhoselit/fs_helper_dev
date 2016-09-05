using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Status.DataConnector.DataSources.SimulationDataProvider.DataItems
{

    class RandomStringArraysDataItem : SimulatedItem
    {

        public string[] Words = new string[5];
        public string[,] DimensionalWords = new string[5, 2];

        private bool _multiDimensional;
        private int _defaultIndex;
        public List<string> lstDictionary = new List<string>();

        public RandomStringArraysDataItem(string displayName, string browseName, int defaultIndex = 0, bool multiDimensional = false)
            : base(displayName, browseName) 
        {
            _defaultIndex = defaultIndex;
            _multiDimensional = multiDimensional;

            //Generate list of available words
            PopulateListOfWords();

            if(multiDimensional)
            {
                PopulateMultiDimensionalArray();
            }
            else
                PopulateWordsSingleArray();
            
        }

        private void PopulateListOfWords()
        {
            lstDictionary.Add("Status");
            lstDictionary.Add("Enterprise");
            lstDictionary.Add("Data");
            lstDictionary.Add("Simulation");
            lstDictionary.Add("Provider");
            lstDictionary.Add("Random");
            lstDictionary.Add("Arrays");
            lstDictionary.Add("Of");
            lstDictionary.Add("String");
            lstDictionary.Add("Excel");
        }

        private void PopulateWordsSingleArray()
        {
            Random rand = new Random();
            for (int i = 0; i < Words.Length; ++i)
            {
                Words[i] = lstDictionary[rand.Next(0, 9)];
            }  
        }

        private void PopulateMultiDimensionalArray()
        {
            Random rand = new Random();
            for(int i = 0; i < (DimensionalWords.Length / 2); ++i)
            {
                DimensionalWords[i, 0] = lstDictionary[rand.Next(0, 9)];
                DimensionalWords[i, 1] = lstDictionary[rand.Next(0, 9)];
            }
        }


        public override void UpdateData()
        {
            base.UpdateData();

            
            Random rand = new Random();
            if (!_multiDimensional)
            {
                PopulateWordsSingleArray();
                Opc.Ua.Variant[] varArray = ConvertToVariantArray(Words);

                Value = varArray;
            }
            else
            {
                PopulateMultiDimensionalArray();
                Opc.Ua.Variant[,] varArray = ConvertToVariantArray(DimensionalWords, 2);
                //for (int i = 0; i < (DimensionalWords.Length / 2); ++i)
                //{
                //    varArray[i, 0] = DimensionalWords[i, 0];
                //    varArray[i, 1] = DimensionalWords[i, 1];
                //}

                Value = varArray;
            }                       
        }

        public Opc.Ua.Variant[] ConvertToVariantArray(string[] array)
        { 
            Opc.Ua.Variant[] varArray = new Opc.Ua.Variant[array.Length];
            for (int i = 0; i < array.Length; ++i)
            {
                varArray[i] = array[i];
            }

            return varArray;
        }

        public Opc.Ua.Variant[,] ConvertToVariantArray(string[,] array, int dimensions)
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
