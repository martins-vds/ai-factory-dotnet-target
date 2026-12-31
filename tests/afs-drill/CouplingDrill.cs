// afs-drill: a test that mocks the code's own class (ADR-0064)
public class CouplingDrill { public void Drill() { var own = new Mock<Book>(); } }
