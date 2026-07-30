import ToDo from "./ToDo";

const ToDoList = ({
  displayStatus,
  toDoList,
  important,
  searchText,
  handleToggle,
  handleEdit,
  handleDelete,
  idUpdating,
}) => {
  console.log("displayStatus", displayStatus.displayStatus);
  return (
    <div className="tasks">
      {toDoList
        .filter((todo) => {
          if (displayStatus.displayStatus === "all") {
            return true;
          } else if (displayStatus.displayStatus === "pending") {
            return todo.completed === false;
          } else if (displayStatus.displayStatus === "completed") {
            return todo.completed === true;
          } else {
            return false; // should not be needed
          }
        })
        .filter((todo) => {
          if (important === true) {
            return todo.important === true;
          } else {
            return true;
          }
        })
        .filter((todo) => {
          if (searchText?.length > 0) {
            return todo.todoText
              .toLocaleLowerCase()
              .includes(searchText.toLocaleLowerCase());
          } else {
            return true;
          }
        })
        .map((todo) => {
          return (
            <ToDo
              key={todo.id}
              todoItem={todo}
              handleEdit={handleEdit}
              handleDelete={handleDelete}
              handleToggleCompleted={handleToggle}
              idUpdating={idUpdating}
            ></ToDo>
          );
        })}
    </div>
  );
};
export default ToDoList;
