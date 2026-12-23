import {useState, useEffect} from 'react';
import Item from './Item';

const Items = () => {
  const [items, setItems] = useState([]);
  
    useEffect(() => 
      { 
      const fetchItems = async () => 
      {
        try 
        {
          console.log('Fetching items...');
          const result = await fetch('http://localhost:5070/items');
          const data = await result.json();
          console.log('Fetched');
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
    <div className='grid grid-cols-3'>
        { items.map((item) => <Item key={item.id} item={item} /> ) }
    </div>
  )
}

export default Items