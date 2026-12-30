namespace DS9.Domain;
public sealed record Movement(string Sku,int Delta,string Reference);
public sealed class StockLedger {
 private readonly Dictionary<string,int> stock=new(StringComparer.OrdinalIgnoreCase);
 private readonly Dictionary<string,Movement> ledger=new(StringComparer.Ordinal);
 public int Balance(string sku)=>stock.GetValueOrDefault(sku);
 public int Count=>ledger.Count;
 public void Post(string sku,int delta,string reference){
  ArgumentException.ThrowIfNullOrWhiteSpace(sku);ArgumentException.ThrowIfNullOrWhiteSpace(reference);
  if(delta==0)throw new ArgumentException("Movement cannot be zero");
  sku=sku.Trim().ToUpperInvariant();reference=reference.Trim();var m=new Movement(sku,delta,reference);
  if(ledger.TryGetValue(reference,out var existing)){if(existing==m)return;throw new InvalidOperationException("Reference conflict");}
  int next=checked(Balance(sku)+delta);if(next<0)throw new InvalidOperationException("Insufficient stock");
  stock[sku]=next;ledger.Add(reference,m);
 }
}
