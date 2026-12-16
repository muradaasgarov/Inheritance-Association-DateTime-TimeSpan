class Book : Product
    {
    public string Genre { get; set; }
    
    public Book(string name, decimal price, string genre) : base(name, price)
    {
        Genre = genre;
    }
    public override string Detail()
    {
        return base.Detail() + $"; Genre:{Genre}";
    }
}

