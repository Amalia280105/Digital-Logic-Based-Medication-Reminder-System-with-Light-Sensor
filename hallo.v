`timescale 1ns/1ps

module hallo;
    reg clk;
    reg reset;
    reg [5:0] sensor;
    wire [2:0] state;
    wire [5:0] actuators;

    hai dut (
        .clk(clk),
        .reset(reset),
        .sensor(sensor),
        .state(state),
        .actuators(actuators)
    );

    initial begin
        $dumpfile("gelombang.vcd");
        $dumpvars(0, hallo);

        clk = 0;
        reset = 1;
        sensor = 0;

        #20 reset = 0;

        #50 sensor = 6'b000001;
        #50 sensor = 6'b000010;
        #50 sensor = 6'b000100;
        #50 sensor = 0;

        #200 $finish;
    end

    always #10 clk = ~clk;  // Clock lebih lambat supaya terlihat jelas

endmodule
