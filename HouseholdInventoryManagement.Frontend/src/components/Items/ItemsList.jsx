import {useState, useEffect} from 'react';
import ItemsListComponent from './ItemsListComponent';

const ItemsList = () => {
    const [items, setItems] = useState([]);
  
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

    useEffect(() => {fetchItems()}, []);
  
    return (
    <div className='grid grid-cols-3'>
        { items.map((item) => <ItemsListComponent key={item.id} item={item} requestFetch={fetchItems} /> ) }
    </div>
  )
}

export default ItemsList