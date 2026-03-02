// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


document.getElementById('calcform').addEventListener('click', async (e) => {
    e.preventDefault()
    // Grab the value from the input
    const selectedInstrument = document.querySelector('input[name="LCMS"]:checked')?.value;
    const retentionTime = document.getElementById('Retention').value;

    // Send it to the C# URL
    const response = await fetch("/api/calc/process", {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            LCMS_used: parseInt(selectedInstrument),
            ret_time: parseFloat(retentionTime)
        })
    });

    // Get the answer back

    const data = await response.json();

     var start_gradient = (data.answer - 10).toFixed(1);
    var end_gradient = (data.answer + 10).toFixed(1);   
   
    //MAKE THIS SHIT INTO SWITCH STATEMENT
    var defaultstart = 5;
    var defaultend = 100;

    switch (true)
    {

        case (start_gradient < 5): document.getElementById('output').innerText = (defaultstart);
            if (end_gradient < 5) {
                document.getElementById('output2').innerText = (defaultstart); break;

            }
            else
            {
                document.getElementById('output2').innerText = (end_gradient); break;

            }
            

        case (end_gradient > 100): if (start_gradient > 100)
        {
            document.getElementById('output').innerText = (defaultend);
        }
        else
        {
            document.getElementById('output').innerText = (start_gradient);
        }
            document.getElementById('output2').innerText = (defaultend);
            break;

        default: document.getElementById('output').innerText = (start_gradient);
            document.getElementById('output2').innerText = (end_gradient);
            break;   
    }

   
    
});
