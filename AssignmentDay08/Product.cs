namespace AssignmentDay08
{
    /*
     Implementing IComparable improves flexibility in sorting by giving your custom objects a built-in,
     standardized way to "rank" themselves against one another.
     Without it, built-in sorting algorithms have no idea how to order complex objects.
     Should a list of Employee objects be sorted by ID, salary, or last name? By implementing IComparable,
     you define the default natural sort order for that class,
     allowing you to pass your objects directly into standard sorting methods.
     */
    class Product : IComparable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }

        public int CompareTo(object? obj)
        {
            if (obj == null) return 1;
            if (obj == this) return 0;
            if (obj is Product otherProduct)
            {
                return this.Price.CompareTo(otherProduct.Price);
            }

            throw new ArgumentException("Object is not a Product");
        }

        public static List<Product> SortProductsByPrice(List<Product> products)
        {
            for (int i = 0; i < products.Count - 1; i++)
            {
                for (int j = 1; j <= products.Count - 1; j++)
                {

                    if (products[i].CompareTo(products[j]) > 0)
                    {
                        Product product = products[i];
                        products[i] = products[j];
                        products[j] = product;
                    }

                }
            }

            return products;
        }
    }


}


