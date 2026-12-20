import {useState, useEffect} from 'react';
import React from 'react'

const App = () => {
  const [items, setItems] = useState([]);

  useEffect(() => 
    { 
    const fetchItems = async () => 
    {
      try 
      {
        console.log('Fetching items...');
        const result = await fetch('http://192.168.0.227:5070/items');
        console.log(`restults${result}`);
        console.log(`status: ${result.status}`);
        const data = await result.json();
        setItems(data);
      }
      catch (error)
      {
        console.log('Error while fetching items', error);
      }
      
    }
    fetchItems();
  }, []);

  return (
    
      <ul>
        {items.map(item => (
          <li key={item.id}>{item.name}</li>
        ))}
      </ul>
    
  )
}

export default App