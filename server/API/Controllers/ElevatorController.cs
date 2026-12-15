using System.Threading.Channels;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("elevators")]
public class ElevatorController : ControllerBase
{
    private readonly ChannelWriter<ElevatorCommand> writer;
    private readonly DispatcherEntity dispatcher;
    public ElevatorController(Channel<ElevatorCommand> channel,
        DispatcherEntity _dispatcher)
    {
        writer = channel.Writer;
        dispatcher = _dispatcher;
    }
    [HttpGet]
    public ActionResult<List<ElevatorResponse>> Get()
    {
        lock (dispatcher.SyncLock)
        {
            var elevatorResponse = dispatcher.Elevators 
                .Select(e => new ElevatorResponse(
                    Id: e.Id,
                    CurrentFloor: e.CurrentFloor,
                    Direction: e.Direction,
                    State: e.State,
                    TargetFloors: e.TargetFloors.ToList()
                )).ToList();
            return Ok(elevatorResponse);
        }
        
    }
    [HttpPost("ChangeToMaintenance")]
    public IActionResult ChangeToMaintenance([FromBody] ChangeToMaintenance request)
    {
        writer.TryWrite(request);

        return Ok();
    }
    [HttpPost("ChangeFromMaintenance")]
    public IActionResult ChangeFromMaintenance([FromBody] ChangeFromMaintenance request)
    {
        writer.TryWrite(request);

        return Ok();
    }
    [HttpPost("CallElevator")]
    public IActionResult CallElevator([FromBody] CallElevator request)
    {
        writer.TryWrite(request);

        return Ok();
    }
    [HttpPost("PickFloor")]
    public IActionResult PickFloor([FromBody] PickFloor request)
    {
        writer.TryWrite(request);

        return Ok();
    }
}