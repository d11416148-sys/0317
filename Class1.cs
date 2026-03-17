using System;

public class Test
{
	public int mid;
	public int final;

    public double GetAvg()
    {
        return(mid + final)/2.0;
    }
    public void  SetGrade(int m, int f)
    {
        mid = m;
        final = f;
	}
}
