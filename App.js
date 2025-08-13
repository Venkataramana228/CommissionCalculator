import logo from './logo.svg';
import './App.css';

//function calculate(){
  // Get calculation from the backend
  // Update results area
//}
  
  const calculate = async () => {
    setError(null);
    try {
      const response = await fetch("/api/commission/calculate", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          localSalesCount: Number(localSales),
          foreignSalesCount: Number(foreignSales),
          averageSaleAmount: Number(averageSale)
        })
      });

      if (!response.ok) {
        throw new Error(`Error: ${response.statusText}`);
      }

      const data = await response.json();
      setResult(data);
    } catch (err) {
      setError(err.message);
    }
  }


function App() {

  const [localSales, setLocalSales] = useState(0);
  const [foreignSales, setForeignSales] = useState(0);
  const [averageSale, setAverageSale] = useState(0);
  const [result, setResult] = useState(null);
  const [error, setError] = useState(null);

  const totalFcamaraCommission = result.totalFcamaraCommission;
  const totalCompetitorCommission = result.totalCompetitorCommission;

  useEffect()
  {
    calculate();
  }
  
  return (
    <div className="App">
      <header className="App-header">
        <div>
        </div>
        <form action={calculate}>
          <label for="localSalesCount">Local Sales Count</label>  
          <input name="localSalesCount"  type="number" value={localSales} onChange={e => setLocalSales(e.target.value)} /><br />

          <label for="foreignSalesCount">Foreign Sales Count</label>  
          <input name="foreignSalesCount" type="number" value={foreignSales} onChange={e => setForeignSales(e.target.value)} /><br />
          
          <label for="averageSaleAmount">Average Sale Amount</label>  
          <input name="averageSaleAmount" type="number" step="0.01" value={averageSale} onChange={e => setAverageSale(e.target.value)}  /><br />

          <button type="submit" onClick={calculate}>Calculate</button>
        </form>
      </header>

      
      {error && <p style={{ color: "red" }}>{error}</p>}
      {result && (
      <div>
        <h3>Results</h3>
        <p>Total FCamara commission: {totalFcamaraCommission}</p>
        <p>Total FCamara commission: {totalCompetitorCommission}</p>
      </div>
      )}
    </div>
  );
}

export default App;
