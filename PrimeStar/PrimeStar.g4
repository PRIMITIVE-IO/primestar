grammar PrimeStar;

program : (functionDecl | object) +;

object : '(' 'obj' ID (valDecl | functionDecl)* ')' ;

valDecl : '(' 'val' ID INT ')' ;

functionDecl : '(' privacyInd 'def' ID ('[' params ']')? expr ')' ;

params : param (',' param )* ;

param  : ID
       | ID ':' type 
       ;

bindings : binding (',' binding)* ;

binding : ID expr ;

expr : '(' 'let' '[' bindings ']' expr ')'  #letExpr
     | list                                 #listExpr
     | OP                                   #opExpr
     | ID                                   #varExpr
     | ID '.' ID                            #scopedVarExpr
     | literal                              #litExpr
     ;

list : '(' expr* ')' ;

literal  : INT ;

function : ID expr* ;

type : 'int' ;

privacyInd : 'public' | 'private' ;

OP  :   '+' | '-' | '*' | '|' | '&' | '=' | '!' | '<' | '>' | '%' | '^' | 'if' | 'comp' ;
ID  :   LETTER (LETTER | [0-9])* ;
fragment
LETTER : [a-zA-Z] ;

INT :   [0-9]+ ;

WS  :   [ \t\n\r]+ -> channel(HIDDEN) ;

SL_COMMENT
    :   '//' .*? '\n' -> skip
    ;