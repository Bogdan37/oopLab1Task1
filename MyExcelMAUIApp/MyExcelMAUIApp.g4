grammar MyExcelMAUIApp;

compileUnit
    : expression EOF
    ;

expression
    : expression '^' expression                         # PowerExpr
    | expression op=('*' | '/' | 'div' | 'mod') expression   # MulDivModExpr
    | expression op=('+' | '-') expression             # AddSubExpr
    | op=('+' | '-') expression                        # UnarySignExpr
    | cell                                             # CellExpr
    | NUMBER                                           # NumberExpr
    | '(' expression ')'                               # ParenExpr
    ;

cell
    : CELL
    ;

CELL
    : [A-Z]+ [0-9]+
    ;

NUMBER
    : [0-9]+ ('.' [0-9]+)?
    ;

DIV  : 'div';
MOD  : 'mod';

WS
    : [ \t\r\n]+ -> skip
    ;

