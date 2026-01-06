if (typeof jQuery === "undefined") {
    throw new Error("jQuery plugins need to be before this file");
}
$(function () {
    "use strict";
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl)
    })

    // Employees Data
    $(document).ready(function () {
        var options = {
            align: 'center',
            chart: {
                height: 750,
                type: 'radialBar',
                align: 'center',
            },
            labels: ['Finance', 'GYH', 'MGMT', 'PS APPS'],
            dataLabels: {
                enabled: false,
            },

            legend: {
                position: 'bottom',
                horizontalAlign: 'center',
                show: true,
            },
            plotOptions: {
                radialBar: {
                    hollow: {
                        margin: 5,
                        size: "30%"
                    },

                    dataLabels: {
                        showOn: "always",
                        name: {
                            offsetY: -10,
                            show: true,
                            color: "#888",
                            fontSize: "13px"
                        },
                        value: {
                            color: "#111",
                            fontSize: "30px",
                            show: true
                        }
                    }
                }
            },
            stroke: {
                lineCap: "round",
            },
            colors: ['#6bcafc', '#46586f', '#5fe1e0', '#ffda55'],
            series: [75, 60, 68, 53],
            responsive: [{
                breakpoint: 480,
                options: {
                    chart: {
                        width: 280
                    },
                    plotOptions: {
                        radialBar: {
                            hollow: {
                                margin: 5,
                                size: "15%"
                            }
                        }
                    },

                    legend: {
                        position: 'top'
                    }
                }
            }]
        }
        var chart = new ApexCharts(document.querySelector("#apex-MainCategories"), options);
        chart.render();
    });

    
    
    
    
    
    
    
    
    
    
    
    
    // Employees Analytics
    $(document).ready(function () {
        var options = {
            series: [{
                name: 'Available',
                data: [4, 19, 7, 35, 14, 27, 9, 12],
            }],
            chart: {
                height: 140,
                type: 'line',
                toolbar: {
                    show: false,
                }
            },
            grid: {
                show: false,
                xaxis: {
                    lines: {
                        show: false
                    }
                },
                yaxis: {
                    lines: {
                        show: false
                    }
                },
            },
            stroke: {
                width: 4,
                curve: 'smooth',
                colors: ['var(--chart-color2)'],
            },
            xaxis: {
                type: 'datetime',
                categories: ['1/11/2021', '2/11/2021', '3/11/2021', '4/11/2021', '5/11/2021', '6/11/2021', '7/11/2021', '8/11/2021'],
                tickAmount: 10,
                labels: {
                    formatter: function (value, timestamp, opts) {
                        return opts.dateFormatter(new Date(timestamp), 'dd MMM')
                    }
                }
            },
            fill: {
                type: 'gradient',
                gradient: {
                    shade: 'dark',
                    gradientToColors: ["var(--chart-color3)"],
                    shadeIntensity: 1,
                    type: 'horizontal',
                    opacityFrom: 1,
                    opacityTo: 1,
                    stops: [0, 100, 100, 100],
                },
            },
            markers: {
                size: 3,
                colors: ["#FFA41B"],
                strokeColors: "#ffffff",
                strokeWidth: 2,
                hover: {
                    size: 7,
                }
            },
            yaxis: {
                show: false,
                min: -10,
                max: 50,
            }
        };

        var chart = new ApexCharts(document.querySelector("#apex-emplyoeeAnalytics"), options);
        chart.render();
    });

    // Hr Resorce
    $(document).ready(function () {

        var options = {
            series: [{
                name: 'Vacations ',
                data: [45, 25, 44, 23, 25, 41, 32, 25]
            }, {
                name: 'permissions',
                data: [45, 12, 25, 22, 19, 22, 29, 23]
            }, {
                name: 'assignments',
                data: [45, 25, 32, 25, 22, 65, 44, 23]
            }, {
                name: 'Medical insurance requests',
                data: [32, 25, 22, 11, 22, 29, 16, 25]
            }],
            chart: {
                type: 'bar',
                height: 300,
                width: '100%',
                stacked: true,
                toolbar: {
                    show: false
                },
                zoom: {
                    enabled: true
                }
            },
            plotOptions: {
                bar: {
                    horizontal: false,
                    columnWidth: '30%',
                    distributed: false,
                    colors: {
                        backgroundBarColors: ['#F2F4F6']
                    },
                }
            },

            colors: ['#263952', '#6bcafc', '#5fe1e0', '#dddddd'],
            responsive: [{
                breakpoint: 480,
                options: {
                    legend: {
                        position: 'bottom',
                        offsetX: -10,
                        offsetY: 0
                    }
                }
            }],
            xaxis: {
                categories: ['Jan', 'Feb', 'March', 'Apr', 'May', 'Jun', 'July', 'Aug'],
            },
            legend: {
                position: 'top', // top, bottom
                horizontalAlign: 'right', // left, right
            },
            dataLabels: {
                enabled: false,
            },
            fill: {
                opacity: 1
            }
        };

        var chart = new ApexCharts(document.querySelector("#hiringsources"), options);
        chart.render();
    });
});
