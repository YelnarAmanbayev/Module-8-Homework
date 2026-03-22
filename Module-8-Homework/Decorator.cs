using System;

namespace Decorator
{
    abstract class Beverage
    {
        public abstract string GetDescription();
        public abstract double Cost();
    }

    class Espresso : Beverage
    {
        public override string GetDescription()
        {
            return "Эспрессо";
        }

        public override double Cost()
        {
            return 800;
        }
    }

    class Tea : Beverage
    {
        public override string GetDescription()
        {
            return "Чай";
        }

        public override double Cost()
        {
            return 500;
        }
    }

    class Latte : Beverage
    {
        public override string GetDescription()
        {
            return "Латте";
        }

        public override double Cost()
        {
            return 1200;
        }
    }

    class Mocha : Beverage
    {
        public override string GetDescription()
        {
            return "Мокка";
        }

        public override double Cost()
        {
            return 1400;
        }
    }

    abstract class BeverageDecorator : Beverage
    {
        protected Beverage beverage;

        public BeverageDecorator(Beverage beverage)
        {
            this.beverage = beverage;
        }

        public override string GetDescription()
        {
            return beverage.GetDescription();
        }

        public override double Cost()
        {
            return beverage.Cost();
        }
    }

    class Milk : BeverageDecorator
    {
        public Milk(Beverage beverage) : base(beverage) { }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", молоко";
        }

        public override double Cost()
        {
            return beverage.Cost() + 200;
        }
    }

    class Sugar : BeverageDecorator
    {
        public Sugar(Beverage beverage) : base(beverage) { }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", сахар";
        }

        public override double Cost()
        {
            return beverage.Cost() + 50;
        }
    }

    class WhippedCream : BeverageDecorator
    {
        public WhippedCream(Beverage beverage) : base(beverage) { }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", взбитые сливки";
        }

        public override double Cost()
        {
            return beverage.Cost() + 250;
        }
    }

    class Syrup : BeverageDecorator
    {
        public Syrup(Beverage beverage) : base(beverage) { }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", сироп";
        }

        public override double Cost()
        {
            return beverage.Cost() + 180;
        }
    }

    class Chocolate : BeverageDecorator
    {
        public Chocolate(Beverage beverage) : base(beverage) { }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", шоколад";
        }

        public override double Cost()
        {
            return beverage.Cost() + 300;
        }
    }

    class Cinnamon : BeverageDecorator
    {
        public Cinnamon(Beverage beverage) : base(beverage) { }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", корица";
        }

        public override double Cost()
        {
            return beverage.Cost() + 100;
        }
    }
}