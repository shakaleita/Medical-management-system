using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var s=new StockLedger();s.Post("GLOVE",10,"r1");s.Post("glove",10,"r1");Check(s.Balance("GLOVE")==10);s.Post("GLOVE",-3,"r2");Reject(()=>s.Post("GLOVE",-8,"r3"));Reject(()=>s.Post("GLOVE",3,"r1"));Check(s.Balance("GLOVE")==7&&s.Count==2);
Console.WriteLine($"PASS: {passed} domain assertions");
