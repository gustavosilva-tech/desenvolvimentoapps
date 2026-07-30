// See https://aka.ms/new-console-template for more information
using RoupaShopDomain.Models;
using RoupaShopInfraestrutura;
using System.Diagnostics;
using RoupaShopInfraestrutura.repositories;
using RoupaShopDomain.SeekWork;

namespace ConsoleApp
{
    public class menu
    {

        public static void menuprincipal()
        {

            Console.WriteLine("Bem vindo a Crocadress!!!");

            #region menu

            var exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("------ Bem vindo à Crocadress ------");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Registo");
                Console.WriteLine("0. Exit");
                Console.WriteLine("\n Select Option: ");

                var option = Console.ReadLine();


                switch (option)
                {
                    case "1":
                        Login();
                        WaitByClick();
                        break;

                    case "2":
                        Registo();
                        WaitByClick();
                        break;

                    case "0":
                        exit = true;
                        break;


                    default:
                        Console.WriteLine("Opçao Invalida (0, 1, 2)");
                        WaitByClick();
                        break;

                }

            }

        }
        #endregion


        #region funcionalidades

        static void WaitByClick()
        {
            Console.WriteLine("\n Pressionar alguma tecla para prosseguir...");
            Console.ReadLine();
        }

        static async void Login()
        {
            Console.Clear();
            Console.Title = "Login";
            using (var uow = new UnitOfWork())
            {

                string n;
                string passw;
                Console.WriteLine("\nLogin:");
                Console.WriteLine("Nome:");
                n = Console.ReadLine();
                Console.WriteLine("Password:");
                passw = Console.ReadLine();
                var usernome = uow.UsuarioRepositorio.FindbyName(n);

                if (usernome.Password == passw && usernome.Nome == n)
                {
                    Console.WriteLine("A ir para o Menu da Loja....");
                    Thread.Sleep(1400);


                    Console.Clear();
                    Console.Title = "Login";
                    Console.Write("\n\n");
                    Console.WriteLine($"User:{usernome.Nome}\n");
                    Console.WriteLine("1. Analisar a conta");
                    Console.WriteLine("2. Ver os produtos disponiveis");
                    Console.WriteLine("3. Adicionar Produtos ao carrinho");
                    Console.WriteLine("4. Adicionar Produtos aos favoritos");
                    Console.WriteLine("5. Ver o meu carrinho");
                    Console.WriteLine("6. Ver os fornecedores que existem");
                    Console.WriteLine("0. Sair");
                    Console.WriteLine("introduzir uma opção:");

                    var option = Console.ReadLine();


                    switch (option)
                    {

                        case "1":
                            listarMinhaconta(usernome.Id);
                            Console.ReadKey();
                            break;

                        case "2":
                            listarProdutos();
                            Console.ReadKey();
                            break;

                        case "3":
                            int Idcompra, IdUser, IdProduto, Quantidade;
                            float Total;
                            Console.WriteLine("Id da compra:");
                            Idcompra = int.Parse(Console.ReadLine());
                            Console.WriteLine("Id do User:");
                            IdUser = int.Parse(Console.ReadLine());
                            listarProdutos();
                            Console.WriteLine("Id do Produto:");
                            IdProduto = int.Parse(Console.ReadLine());
                            Console.WriteLine("Quantidade:");
                            Quantidade = int.Parse(Console.ReadLine());
                            Console.WriteLine("Total:");
                            Total = float.Parse(Console.ReadLine());
                            using (var registarcarrinho = new RoupaShopDBcontext())
                            {
                                var carrinho = new Carrinho
                                {
                                    Id = Idcompra,
                                    UserId = IdUser,
                                    ProdutoId = IdProduto,
                                    Quantidade = Quantidade,
                                    Total = Total,

                                    //prencher
                                };
                                registarcarrinho.Add(carrinho);
                                registarcarrinho.SaveChanges();
                            }

                            Console.WriteLine("Adicionado ao carrinho com sucesso, pressione Enter para Continuar");
                            Console.ReadKey();
                            break;

                        case "4":
                            int idproduto, iduser;
                            Console.WriteLine("Id do User:");
                            iduser = int.Parse(Console.ReadLine());
                            listarProdutos();
                            Console.WriteLine("Id do Produto:");
                            idproduto = int.Parse(Console.ReadLine());
                            using (var adicionarfavoritos = new RoupaShopDBcontext())
                            {
                                var favoritos = new Favoritos
                                {
                                    UserId = iduser,
                                    ProdutoId = idproduto,


                                    //prencher
                                };
                                adicionarfavoritos.Add(favoritos);
                                adicionarfavoritos.SaveChanges();
                            }

                            Console.WriteLine("Adicionado com sucesso, pressionar Enter para Continuar");
                            Console.ReadKey();
                            break;

                        case "5":

                            listarcarrinho(usernome.Id);
                            Console.ReadKey();
                            break;


                        case "6":

                            listarfornecedores();
                            Console.ReadKey();
                            break;

                        case "0":
                            Console.WriteLine("A fechar a aplicação....");
                            Thread.Sleep(1400);
                            Environment.Exit(0);
                            break;

                        default:

                            Console.WriteLine("Erro: Opção Invalida:\n pressione enter para continuar.");
                            Console.ReadKey();

                            break;



                    }




                }
                else if (usernome.Password == null && usernome.Nome == null)
                {
                    Console.WriteLine("Erro: Password ou username Incorretos:\n pressione enter para continuar.");
                    Console.ReadKey();
                }





            }
        }


        static async void Registo()
        {
            Console.Clear();
            Console.Title = "Registo";
            Console.WriteLine("\n\n");

            string nome, pass, mail, morada, contacto, localidade, codigopostal;
            Console.WriteLine("Nome:");
            nome = Console.ReadLine();
            Console.WriteLine("Password:");
            pass = Console.ReadLine();
            Console.WriteLine("Email:");
            mail = Console.ReadLine();
            Console.WriteLine("Morada:");
            morada = Console.ReadLine();
            Console.WriteLine("Contacto:");
            contacto = Console.ReadLine();
            Console.WriteLine("Localidade:");
            localidade = Console.ReadLine();
            Console.WriteLine("CodigoPostal:");
            codigopostal = Console.ReadLine();

            using (var adicionaruser = new RoupaShopDBcontext())
            {
                var user = new Usuario
                {
                    Nome = nome,
                    Password = pass,
                    Mail = mail,
                    Morada = morada,
                    Contacto = contacto,
                    Localidade = localidade,
                    CodigoPostal = codigopostal,


                };
                adicionaruser.Add(user);
                adicionaruser.SaveChanges();



            }
            Console.WriteLine("Usuario Criado!, pressione Enter para Continuar");
            Console.ReadKey();


        }


        public static void listarMinhaconta(int id)
        {
            using (var uow = new UnitOfWork())
            {
                var MinhacontaList = uow.UsuarioRepositorio.FindbyId(id);

                Console.WriteLine("____________________________________________________________________________");
                Console.WriteLine($"|Nome:{MinhacontaList.Nome}\n|Password:{MinhacontaList.Password} \n");
                Console.WriteLine("____________________________________________________________________________");
            }
            Console.WriteLine("1 -> Editar Conta \n2 -> Eliminar Conta\n0 -> Sair ");
            int op = int.Parse(Console.ReadLine());
            switch (op)
            {

                case 1:
                    string nome, password;
                    Console.WriteLine("Nome:");
                    nome = Console.ReadLine();
                    Console.WriteLine("Password:");
                    password = Console.ReadLine();
                    using (var use = new RoupaShopDBcontext())
                    {


                        var user = new Usuario
                        {
                            Id = id,
                            Nome = nome,

                        };
                        use.Update(user);
                        use.SaveChanges();
                        Console.WriteLine("Alterações feitas com Sucesso, pressione Enter para Continuar");
                        Console.ReadKey();
                    }
                    break;

                case 2:
                    using (var n = new UnitOfWork())
                    {
                        var buscarConta = n.UsuarioRepositorio.FindbyId(id);
                        n.UsuarioRepositorio.Delete(buscarConta);
                        n.Save();
                    }
                    Console.WriteLine("Conta Eliminada com Sucesso, pressione Enter para Continuar");
                    Console.ReadKey();
                    Console.WriteLine("A Fechar a aplicação....");
                    Thread.Sleep(1400);
                    Environment.Exit(0);
                    break;
                case 0:
                    Console.Clear();
                    Console.WriteLine("\n\n");
                    Console.WriteLine("pressione enter para Mudar o Menu");

                    break;

                default:
                    Console.WriteLine("Erro: Opção incorreta:\n pressione enter para continuar.");
                    Console.ReadKey();
                    break;



            }
        }
        public static void listarProdutos()
        {
            using (var listar = new UnitOfWork())
            {
                var produtoList = listar.ProdutoRepositorio.FindAll();

                foreach (var produtos in produtoList)
                {
                    Console.WriteLine("____________________________________________________________________________");
                    Console.WriteLine($"|Nome:{produtos.Nome}\n|Marca:{produtos.Marca}\n|Preco:{produtos.Preco}");
                    Console.WriteLine("____________________________________________________________________________");

                }



            }
        }



        public static void listarcarrinho(int id)
        {
            using (var procuraruser = new UnitOfWork())
            {

                var carrinhouser = procuraruser.CarrinhoRepositorio.FindAllByUserId(id);


                foreach (var carrinho in carrinhouser)
                {
                    Console.WriteLine("____________________________________________________________________________");
                    Console.WriteLine($"|Id{carrinho.Id}\n|Quantidade: {carrinho.Quantidade}\n|Total: {carrinho.Total}\n|ProdutoId: {carrinho.ProdutoId} " +
                                     $"\n|UserId: {carrinho.UserId} ");
                    Console.WriteLine("____________________________________________________________________________");


                }

            }

        }




        public static void listarfornecedores()
        {
            using (var listar = new UnitOfWork())
            {
                var fornecedoresList = listar.FornecedorRepositorio.FindAll();

                foreach (var fornecedores in fornecedoresList)
                {
                    Console.WriteLine("____________________________________________________________________________");
                    Console.WriteLine($"|Id:{fornecedores.Id}\n|Nome da Marca:{fornecedores.nomedamarca}\n|Email:{fornecedores.email}\n|Contacto:{fornecedores.contacto}\n|ProdutoId:{fornecedores.ProdutoId}");
                    Console.WriteLine("____________________________________________________________________________");

                }



            }
        }





    }

}
#endregion