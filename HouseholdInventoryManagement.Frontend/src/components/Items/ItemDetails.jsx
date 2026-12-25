import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";

const ItemDetails = ( { editItem = false } ) => {

  const {itemId} = useParams();
  const [item, setItem] = useState([]);
  const [prevName, setPrevName] = useState("");

  const navigate = useNavigate();

  useEffect(() => {
    const getItemAsync = async () => {
        try{
        console.log(`GET item from id: ${itemId}`);
        const result = await fetch(`http://localhost:5070/items/${itemId}`,
            {method: "GET"});
        const data = await result.json();
        console.log(`Retrieved item: `, {data});
        setItem(data);
        setPrevName(data.name);
        }
        catch (err){
            console.log(`Could not retrieve ${itemId}: `, err);
        }
        
    }
    if (editItem) getItemAsync();
    },
    [itemId, editItem]);

    const onChangeName = (e) => {
        setItem(prevState => ({
            ...prevState,
            name: e.target.value})
        )
    };

    const onSubmitForm = async (e) => {
        console.log("Submit clicked");
        //prevents form to refresh the page 
        e.preventDefault();

        const url = `http://localhost:5070/items${editItem ? `/${item.id}` : ""}`
        const method = editItem ? "PUT" : "POST";

        try{
             const result = await fetch(url,
            {
                method: method,
                headers: {
                    "Content-Type": "application/json",
                },
                body: JSON.stringify(item)
            });
            if (!result.ok) {
                throw new Error(`HTTP error: ${response.status}`);
            }

            console.log("Success: Item updated");
            navigate("/items");
        }
        catch (err){
            console.error(`Failed to ${method} item:\nItem:`, item, "\nError:", 
                         {error: err});
        }

        
    };

  return (
    <div className="bg-taupe-400 rounded-xl p-5 m-10">
      <h2 className="text-2xl font-semibold text-gray-800">
          {editItem ? `Edit '${prevName}'` : "Add new item"}
      </h2>

      <form onSubmit={onSubmitForm}>
        <div className="flex flex-row items-center my-5 mx-2">
            <label
                htmlFor="itemName"
                className="text-gray-800"
            >
                New name:
            </label>

            <input
                type="text"
                id="itemName"
                value={item?.name ?? ""}
                onChange={onChangeName}
                className="flex-1 min-w-0 px-3 py-2 mx-2
                           border border-gray-400 rounded-md
                           bg-white text-gray-800
                           focus:outline-none focus:border-green-700"
            />
        </div>

        <div className="flex justify-end">
            <button
                type="submit"
                disabled={!item}
                className="bg-green-800 hover:bg-green-700
                           text-white font-medium
                           rounded-lg px-8 py-2
                           disabled:opacity-50
                           cursor-pointer"
            >
                Save
            </button>
        </div>
    </form>
</div>
  )
}

export default ItemDetails