namespace baitap_buoi2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int i = 123;
            long l = 12345678901234;
            float f = 3.14f;
            double d = 3.14159265358979;
            decimal dec = 3.1415926535897932384626433832m;
            char c = 'A';
            string s = "What your name ?";
            bool b = true;

            Console.WriteLine("Bài 1: Các kiểu dữ liệu :");
            Console.WriteLine("Số int {0}", i);
            Console.WriteLine("Số long {0}", l);
            Console.WriteLine("Số float {0}", f);
            Console.WriteLine("Số double {0}", d);
            Console.WriteLine("Số decimal {0}", dec);
            Console.WriteLine("Kí tự char {0}", c);
            Console.WriteLine("Chuỗi string {0}", s);
            Console.WriteLine("Giá trị boolean {0}", b);
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Bài 2 : Test overflow của byte và sbyte");
            byte byteMax = byte.MaxValue;
            sbyte sbyteMax = sbyte.MaxValue;
            Console.WriteLine("Khi chưa tràn !");
            Console.WriteLine("Giá trị lớn nhất của byte: {0}", byteMax);//11111111
            Console.WriteLine("Giá trị lớn nhất của sbyte: {0}", sbyteMax);//01111111 dùng bù 2
            Console.WriteLine("Khi chàn !");
            byteMax += 1;
            sbyteMax += 1;
            Console.WriteLine("Giá trị lớn nhất của byte: {0}", byteMax);//100000000 : tràn về 0
            Console.WriteLine("Giá trị lớn nhất của sbyte: {0}", sbyteMax);//10000000 : tràn về -128 dùng bù 2
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Bài 3 : Nhập lương của bạn :");
            decimal luong;
            const decimal luongRonaldo = 200000000;
            Console.Write("Nhập lương của bạn (triệu): ");
            luong = Convert.ToDecimal(Console.ReadLine());
            luong = luong * 1000000;
            Console.WriteLine("Một phút bạn làm ra :{0} VNĐ", luong / 26 / 8 / 60);
            Console.WriteLine("Bạn bằng {0}% của Ronaldo", (luong / 26 / 8 / 60) / luongRonaldo * 100);

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Bài 4 : Thực hành Boxing and Unboxing :");
            int a = 123;//nằm trong stack
            // Boxing
            object obj = a;//nằm trong heap
            Console.WriteLine("Giá trị sau khi Boxing: {0}", obj);

            // Unboxing
            int b2 = (int)obj;//nằm trong stack
            Console.WriteLine("Giá trị sau khi Unboxing: {0}", b2);
            //ưu điểm : tiết kiệm bộ nhớ khi sử dụng object
            //nhược điểm : tốn thời gian chuyển đổi giữa stack và heap

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Bài 5 :Sự khác biệt giữa Float , Double và Decimal :");
            //Là ở số lượng chữ số mà mỗi kiểu dữ liệu có thể biểu diễn chính xác do số lượng bit được sử dụng để lưu trữ chúng khác nhau.
            // Float sử dụng 32 bit, Double sử dụng 64 bit và Decimal sử dụng 128 bit.
            //Với các số không quá lớn hoặc quá nhỏ và không yêu cầu độ chính xác cao, Float có thể là lựa chọn tốt vì nó sử dụng ít bộ nhớ hơn.
            float numFloat = float.MaxValue;
            double numDouble = double.MaxValue;
            decimal numDecimal = decimal.MaxValue;
            Console.WriteLine("Giá trị Float: {0}", numFloat);
            Console.WriteLine("Giá trị Double: {0}", numDouble);
            Console.WriteLine("Giá trị Decimal: {0}", numDecimal);
        }
    }
}
