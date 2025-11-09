using Antlr4.Runtime.Misc;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace MyExcelMAUIApp
{
    public class MyExcelVisitor : MyExcelMAUIAppBaseVisitor<double>
    {
        private readonly Dictionary<string, double> _cellValues;

        public MyExcelVisitor(Dictionary<string, double> cellValues)
        {
            _cellValues = cellValues;
        }

        public override double VisitCompileUnit(MyExcelMAUIAppParser.CompileUnitContext context)
        {
            return Visit(context.expression());
        }

        public override double VisitNumberExpr(MyExcelMAUIAppParser.NumberExprContext context)
        {
            double result = double.Parse(context.GetText());
            Debug.WriteLine($"Number: {result}");
            return result;
        }

        public override double VisitCellExpr(MyExcelMAUIAppParser.CellExprContext context)
        {
            string cellName = context.cell().GetText();
            if (_cellValues.TryGetValue(cellName, out double value))
            {
                return value;
            }
            return 0.0; // якщо комірка пуста
        }

        public override double VisitParenExpr(MyExcelMAUIAppParser.ParenExprContext context)
        {
            return Visit(context.expression());
        }

        public override double VisitPowerExpr(MyExcelMAUIAppParser.PowerExprContext context)
        {
            double left = Visit(context.expression(0));
            double right = Visit(context.expression(1));
            Debug.WriteLine($"{left} ^ {right}");
            return Math.Pow(left, right);
        }

        public override double VisitMulDivModExpr(MyExcelMAUIAppParser.MulDivModExprContext context)
        {
            double left = Visit(context.expression(0));
            double right = Visit(context.expression(1));

            switch (context.op.Text)
            {
                case "*":
                    return left * right;
                case "/":
                    return left / right;
                case "div":
                    return Math.Floor(left / right);
                case "mod":
                    return left % right;
                default:
                    throw new Exception($"Unknown operator {context.op.Text}");
            }
        }

        public override double VisitAddSubExpr(MyExcelMAUIAppParser.AddSubExprContext context)
        {
            double left = Visit(context.expression(0));
            double right = Visit(context.expression(1));

            if (context.op.Text == "+")
                return left + right;
            else
                return left - right;
        }

        public override double VisitUnarySignExpr(MyExcelMAUIAppParser.UnarySignExprContext context)
        {
            double value = Visit(context.expression());
            if (context.op.Text == "-")
                return -value;
            return value;
        }
    }
}
