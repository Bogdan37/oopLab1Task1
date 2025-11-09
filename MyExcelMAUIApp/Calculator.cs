using Antlr4.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExcelMAUIApp
{
    public static class Calculator
    {
        public static double Evaluate(string expression, Dictionary<string, double> cellValues)
        {
            var lexer = new MyExcelMAUIAppLexer(new AntlrInputStream(expression));
            lexer.RemoveErrorListeners();
            lexer.AddErrorListener(new ThrowExceptionErrorListener());

            var tokens = new CommonTokenStream(lexer);
            var parser = new MyExcelMAUIAppParser(tokens);
            parser.RemoveErrorListeners();
            parser.AddErrorListener(new ThrowExceptionErrorListener());

            var tree = parser.compileUnit();
            var visitor = new MyExcelVisitor(cellValues);

            return visitor.Visit(tree);
        }
    }
}

