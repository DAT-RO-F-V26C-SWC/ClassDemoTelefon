using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ClassDemoTelefon
{
    public class Mobile
    {

        // instans felter

        private string _vendor;
        private string _model;
        private string _color;
        private int _storage;
        private int _price;

        // konstruktører

        public Mobile()
        {
            _vendor = "";
            _model = "";
            _color = "";
            _storage = 0;
            _price = 0;
        }
        public Mobile(string vendor, string model, string color, int storage, int price)
        {
            _vendor = vendor;
            _model = model;
            _color = color;
            _storage = storage;
            _price = price;
        }

        // propeerties
        public string Vendor
        {
            get { return _vendor; }
            set { _vendor = value; }
        }
        public string Model
        {
            get { return _model; }
            set { _model = value; }
        }
        public string Color
        {
            get { return _color; }
            set { _color = value; }
        }
        public int Storage
        {
            get { return _storage; }
            set { _storage = value; }
        }
        public int Price
        {
            get { return _price; }
            set { _price = value; }
        }


        // metoder 
        public override string ToString()
        {
            return "Mobile: Mærke=" + Vendor + ", Model= " + Model + ", Farve= " + Color +
                ", Lager= " + Storage + ", Pris= " + Price;
        }


    }
}
