import { useState, useEffect } from 'react';
import Heading from './Heading';
import BowlerTable from './BowlerTable';

function App() {
  const [bowlers, setBowlers] = useState([]);

  useEffect(() => {
    fetch('http://localhost:5021/api/bowlers')
      .then(res => res.json())
      .then(data => setBowlers(data));
  }, []);

  return (
    <div>
      <Heading />
      <BowlerTable bowlers={bowlers} />
    </div>
  );
}

export default App;