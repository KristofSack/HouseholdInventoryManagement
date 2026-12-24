import { IoIosArrowDown, IoIosArrowUp } from "react-icons/io";
import { useEffect, useState } from "react";
import { Link } from "react-router-dom";

const ItemsListComponent = ({ item, requestFetch}) => {
  const [expanded, setExpanded] = useState(false);

  const DeleteItem = () => {
    const DeleteItemAsync = async () =>
    {
      try{
        console.log(`Remove item ${item.name} from database`);
      await fetch(`http://localhost:5070/items/${ item.id }`, 
                  {method: "DELETE"});
      console.log("Requesting refresh");
      await requestFetch();
      console.log(`${item.name} removed from database`);
      }
      catch(err)
      {
        console.log("Failed to remove item from database: ", err)
      }
    }
    DeleteItemAsync();

  };
  
  return (
    <div className="bg bg-gray-500 rounded-3xl p-4 m-2 ">
      <h1 className="text-xl font-bold wrap-break-word">{ item.name }</h1>
      <button onClick={() => setExpanded((expanded) => !expanded)}>
        {expanded ? <IoIosArrowUp /> : <IoIosArrowDown />}
      </button>
      {expanded && <div>
        <h2>{`Item id: ${item.id}`}</h2>
        <div className="flex ">
          <Link className="flex-1 mr-1 text-center
          bg bg-blue-200 hover:bg-blue-300
          rounded-2xl"
          to={`/edit-item/${item.id}`}>
            Edit
            </Link>
          <button className="flex-1 ml-1
          text-white
          bg bg-red-600 hover:bg-red-700 
          rounded-2xl "
          onClick={DeleteItem}>
            Delete
            </button>
        </div>
      </div>}
    </div>
  )
}

export default ItemsListComponent