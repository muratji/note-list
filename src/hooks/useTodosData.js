import useGeneralizedCrudMethods from "./useGeneralizedCrudMethods";

const useTodosData = () => {
  const url = "/api/todo";
  const errorNotificationFn = (error) => {
    console.log("Error From useTodosData", error);
  };

  const {
    data,
    error,
    loadingStatus,
    createRecord,
    updateRecord,
    deleteRecord,
    reFetch,
  } = useGeneralizedCrudMethods(url, errorNotificationFn);

  function createTodo(rec, callbackDone) {
    createRecord(rec, callbackDone);
  }

  function updateTodo(rec, callbackDone) {
    updateRecord(rec, callbackDone);
  }

  function deleteTodo(id, callBackDone) {
    deleteRecord(id, callBackDone);
  }

  return {
    todoList: data,
    loadingStatus,
    error,
    createTodo,
    updateTodo,
    deleteTodo,
    reFetch,
  };
};

export default useTodosData;
