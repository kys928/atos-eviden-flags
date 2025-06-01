using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class PrintedOrdersViewModel
{
    public List<OrderBedrukteVlaggenDTO> PrintedOrders { get; set; } = new();
    public List<LeverancierDTO> AllLeveranciers { get; set; } = new();
    public List<OrderBedrukteVlaggenRegelsDTO> AllRows { get; set; } = new();
    public List<PrijsopgaveBedrukteVlaggenDTO> AllPrijsopgaves { get; set; } = new();
    public List<PrijsopgaveBedrukteVlaggenRegelsDTO> AllPrijsopgaveRows { get; set; } = new();
    public List<KlantDTO> AllClients { get; set; }
    public List<WerknemersDTO> AllEmployees { get; set; }
    public KlantDTO? selectedClient { get; set; }
    

    public PrintedOrdersViewModel() { }
    public PrintedOrdersViewModel(List<KlantDTO> allClients, List<OrderBedrukteVlaggenDTO> printedOrders,
                                    List<LeverancierDTO> leveranciers, List<OrderBedrukteVlaggenRegelsDTO> orderRows, 
                                    List<PrijsopgaveBedrukteVlaggenDTO> allPrijsopgaves, List<PrijsopgaveBedrukteVlaggenRegelsDTO> a,
                                    List<WerknemersDTO> allemployees,
                                    KlantDTO? selectedClient = null){
        AllClients = allClients;
        AllLeveranciers = leveranciers;
        PrintedOrders = printedOrders;
        AllRows = orderRows;
        AllPrijsopgaves = allPrijsopgaves;
        this.selectedClient = selectedClient;
        AllEmployees = allemployees;
        AllPrijsopgaveRows = a;
    }

    
}
