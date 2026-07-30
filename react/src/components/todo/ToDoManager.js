import { useContext, useState } from "react";
import ToDoList from "./ToDoList";
import { ToDosDataContext } from "../../contexts/ToDosDataContext";
import ToDoAddForm from "./ToDoAddForm";
import ToDoEditForm from "./ToDoEditForm";

const ToDoManager = (displayStatus, important, searchText, darkTheme) => {
  const { todoList, createTodo, updateTodo, deleteTodo } =
    useContext(ToDosDataContext);
  const [todoRecord, setTodoRecord] = useState({
    todoText: "",
    completed: false,
    importnant: false,
  });

  const [idUpdating, setIdUpdating] = useState(0);
  const [addOrEdit, setAddOrEdit] = useState("add");

  const handleToggle = (id) => {
    const rec = todoList.find((rec) => rec.id === id);
    const recUpdated = {
      ...rec,
      completed: !rec.completed,
    };
    setIdUpdating(rec.id);
    updateTodo(recUpdated, () => {
      setIdUpdating(0);
    });
  };

  const add = (todoText) => {
    createTodo({
      todoText: todoText,
      completed: false,
      important: false,
    });
    console.log(todoText);
  };

  const handleUpdate = () => {
    setIdUpdating(todoRecord.id);
    setAddOrEdit("add");
    updateTodo(todoRecord, () => {
      setIdUpdating(0);
    });
  };

  const handleDelete = (id) => {
    deleteTodo(id);
  };

  const handleEdit = (todoItem) => {
    setAddOrEdit("edit");
    setTodoRecord(todoItem);
  };

  if (!todoList) {
    return <div className="loading-state-canvas">Loading...</div>;
  }

  return (
    <>
      <div className="form">
        <ToDoAddForm
          visible={addOrEdit === "add"}
          add={add}
          darkTheme={darkTheme}
        />
        <ToDoEditForm
          visible={addOrEdit === "edit"}
          update={handleUpdate}
          todoRecord={todoRecord}
          setTodoRecord={setTodoRecord}
          setAddOrEdit={setAddOrEdit}
        />
      </div>
      <ToDoList
        displayStatus={displayStatus}
        important={important}
        searchText={searchText}
        toDoList={todoList}
        handleToggle={handleToggle}
        darkTheme={darkTheme}
        handleEdit={handleEdit}
        handleDelete={handleDelete}
        idUpdating={idUpdating}
      />
    </>
  );
};
export default ToDoManager;
