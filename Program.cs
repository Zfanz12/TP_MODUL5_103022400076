DataGeneric<string> data = new DataGeneric<string>("103022400076"); 
data.PrintData();

class DataGeneric<T>
{
    private T Data;

    public DataGeneric(T data)
    {
        this.Data = data;
    }

    public void PrintData()
    {
        Console.WriteLine("Data yang tersimpan adalah: " + Data);
    }
}